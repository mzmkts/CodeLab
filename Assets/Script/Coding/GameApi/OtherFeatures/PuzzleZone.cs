using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Провал попытки: объект вышел за границы комнаты и т.п.</summary>
public class PuzzleFailException : Exception
{
    public PuzzleFailException(string message) : base(message) { }
}

public enum GoalType
{
    /// <summary>Объект убран командой DeleteObject.</summary>
    Removed,

    /// <summary>Мировой угол объекта по оси Y равен value с допуском tolerance градусов.</summary>
    AngleY,

    /// <summary>Объект стоит рядом с точкой target: по горизонтали не дальше tolerance метров.</summary>
    NearPosition,

    /// <summary>
    /// Объект касается target (коллайдер target — маркер/триггер). Подходит для "мост достал до края"
    /// и "батарея лежит на плите". Запас в метрах задаёт tolerance (0 = точное касание).
    /// </summary>
    Touching,

    /// <summary>
    /// Объект лежит на конвейере (на любой ленте) не меньше value секунд (0 = 0.5 с).
    /// Если вода лишь задела ленту и упала, не считается. Target не нужен.
    /// </summary>
    OnConveyor
}

[Serializable]
public class PuzzleGoal
{
    [Tooltip("Имя объекта в сцене, например: Ящик, Панель, Cube 1")]
    public string objectName;
    public GoalType type;

    [Tooltip("AngleY: нужный угол в градусах")]
    public float value;

    [Tooltip("NearPosition: контрольная точка (например, нажимная плита)")]
    public Transform target;

    [Tooltip("AngleY: допуск в градусах. NearPosition: радиус в метрах")]
    public float tolerance = 1f;

    [Tooltip("Дополнительно требовать, чтобы у объекта была ЗАРЯЖЕННАЯ батарея (компонент Battery)")]
    public bool requireCharged;

    [TextArea]
    [Tooltip("Что увидит игрок, если условие не выполнено. По сюжету лучше вопросом.")]
    public string failMessage;
}

/// <summary>
/// Одна головоломка = одна комната. Игрок пишет ОДНУ программу, запускает её,
/// и результат проверяется целиком: решено или нет. Каждая попытка начинается
/// с исходного состояния, при провале всё возвращается на места.
///
/// Объём комнаты — триггер-коллайдер на этом же объекте: он определяет, что игрок
/// в головоломке, и задаёт границы "карты" для объектов.
/// </summary>
[RequireComponent(typeof(Collider))]
public class PuzzleZone : MonoBehaviour
{
    /// <summary>Головоломка, в комнате которой сейчас стоит игрок (или null).</summary>
    public static PuzzleZone Current { get; private set; }

    [Header("Объекты головоломки (стоят на сцене с самого начала)")]
    public List<Transform> trackedObjects = new List<Transform>();

    [Tooltip("Спавнер комнаты: объекты, созданные игроком, удаляются при сбросе")]
    public ObjectSpawner spawner;

    [Tooltip("Объекты, которые физика не должна двигать (стены, панели). Rigidbody станет Is Kinematic, " +
             "и они перестанут падать сквозь пол при повороте. Двигает их только код игрока.")]
    public List<Transform> kinematicObjects = new List<Transform>();

    [Header("Условия решения (должны выполняться все)")]
    public List<PuzzleGoal> goals = new List<PuzzleGoal>();

    [Header("Поведение")]
    [Tooltip("Сколько ждать после конца программы, пока объекты успокоятся, перед проверкой")]
    public int settleMilliseconds = 600;

    [Tooltip("Сколько показывать провал, прежде чем вернуть объекты на места")]
    public int resetDelayMilliseconds = 1500;

    [Header("Что произойдёт при решении (открыть шлюз, включить свет...)")]
    public UnityEvent onSolved;

    [Header("Экран правил (показывается рядом с панелью кода)")]
    public string rulesTitle = "ADMISSION RULES";

    [TextArea(4, 14)]
    [Tooltip("Список команд, которые игроку нужны в этой головоломке. Одна строка = одна команда.")]
    public string rules = "";

    [Header("Реакции для диалогов и эффектов")]
    [Tooltip("Игрок вошёл в комнату (первый раз)")]
    public UnityEvent onEntered;

    [Tooltip("Попытка провалена (в том числе остановлена кнопкой Stop)")]
    public UnityEvent onFailed;

    public bool IsSolved { get; private set; }

    private class Snapshot
    {
        public Transform transform;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public bool active;
        public Battery battery;
        public bool charged;
        public ObjectCharger charger;
    }

    private readonly List<Snapshot> snapshots = new List<Snapshot>();
    private Collider area;
    private bool entered;

    private void Awake()
    {
        area = GetComponent<Collider>();
        area.isTrigger = true;

        foreach (Transform t in kinematicObjects)
        {
            if (t == null)
                continue;

            Rigidbody body = t.GetComponent<Rigidbody>();

            if (body != null)
            {
                body.isKinematic = true;
                body.interpolation = RigidbodyInterpolation.None;
            }
        }

        foreach (Transform t in trackedObjects)
        {
            if (t == null)
                continue;

            snapshots.Add(new Snapshot
            {
                transform = t,
                position = t.position,
                rotation = t.rotation,
                scale = t.localScale,
                active = t.gameObject.activeSelf,
                battery = t.GetComponent<Battery>(),
                charged = t.GetComponent<Battery>() != null && t.GetComponent<Battery>().isCharged,
                charger = t.GetComponent<ObjectCharger>()
            });
        }
    }

    // Подсказки при настройке в редакторе: видны в Console, когда что-то забыто
    private void OnValidate()
    {
        Collider c = GetComponent<Collider>();

        if (c != null && !c.isTrigger)
            Debug.LogWarning("PuzzleZone: коллайдер зоны будет переключён в Is Trigger при запуске.", this);

        foreach (Transform t in kinematicObjects)
        {
            if (t != null && !trackedObjects.Contains(t))
                Debug.LogWarning("PuzzleZone: '" + t.name + "' нет в trackedObjects, сброс его не вернёт.", this);
        }

        foreach (PuzzleGoal g in goals)
        {
            if (string.IsNullOrEmpty(g.objectName))
            {
                Debug.LogWarning("PuzzleZone: у одного из условий не заполнено имя объекта.", this);
                continue;
            }

            bool found = false;

            foreach (Transform t in trackedObjects)
                if (t != null && t.name == g.objectName)
                    found = true;

            if (!found)
                Debug.LogWarning("PuzzleZone: объекта '" + g.objectName + "' из goals нет в trackedObjects (имя должно совпадать точно).", this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Current = this;

        StoryBook.Room story = StoryBook.Get(name);

        if (story != null && !IsSolved)
            ObjectiveHUD.GetOrCreate().Set(story.objective);

        if (!entered)
        {
            entered = true;
            onEntered.Invoke();

            if (story != null && !string.IsNullOrEmpty(story.enterDialogue))
                DialogueUI.GetOrCreate().Play(story.enterDialogue);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && Current == this)
            Current = null;
    }

    private void OnDisable()
    {
        if (Current == this)
            Current = null;
    }

    /// <summary>Вернуть всё как было: убрать созданное игроком, вернуть убранное и сдвинутое.</summary>
    public void ResetState()
    {
        hazardFailure = null;
        Conveyor.ClearRideTimes();
        CableSwap cables = GetComponent<CableSwap>();

        if (cables != null)
            cables.ResetState();

        foreach (IPuzzlePart part in GetComponents<IPuzzlePart>())
            part.ResetPart();

        if (spawner != null)
            spawner.ClearSpawned();

        foreach (Snapshot s in snapshots)
        {
            if (s.transform == null)
                continue;

            s.transform.gameObject.SetActive(s.active);
            s.transform.SetPositionAndRotation(s.position, s.rotation);
            s.transform.localScale = s.scale;

            // Заряд батареи и "память" зарядника тоже возвращаем: иначе вторая попытка начнётся
            // с заряженной батареей, и головоломка решится без зарядки
            if (s.battery != null)
                s.battery.isCharged = s.charged;

            if (s.charger != null)
                s.charger.ForgetBattery();

            Rigidbody rb = s.transform.GetComponent<Rigidbody>();

            if (rb != null && !rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        Physics.SyncTransforms();
    }

    /// <summary>
    /// Убрать объект командой игрока. Объекты комнаты только выключаются
    /// (чтобы сброс мог их вернуть), созданные игроком удаляются.
    /// </summary>
    public void Remove(GameObject obj)
    {
        if (IsTracked(obj.transform))
            obj.SetActive(false);
        else
            Destroy(obj);
    }

    private bool IsTracked(Transform t)
    {
        foreach (Snapshot s in snapshots)
            if (s.transform == t)
                return true;

        return false;
    }

    /// <summary>
    /// Найти объект комнаты по имени, в том числе выключенный. Ищет только среди объектов
    /// этой комнаты (trackedObjects и созданных игроком): чужие комнаты недоступны.
    /// </summary>
    public GameObject FindObject(string objectName)
    {
        foreach (Snapshot s in snapshots)
            if (s.transform != null && s.transform.name == objectName)
                return s.transform.gameObject;

        if (spawner != null)
        {
            foreach (GameObject obj in spawner.spawned)
                if (obj != null && obj.name == objectName)
                    return obj;
        }

        return null;
    }

    /// <summary>
    /// Все объекты головоломки должны оставаться внутри комнаты.
    /// Вызывается после каждой команды игрока; выбрасывает PuzzleFailException.
    /// </summary>
    public void CheckBounds()
    {
        if (hazardFailure != null)
            throw new PuzzleFailException(hazardFailure);

        Bounds bounds = area.bounds;

        foreach (Snapshot s in snapshots)
        {
            if (s.transform == null || !s.transform.gameObject.activeInHierarchy)
                continue;

            if (!bounds.Contains(s.transform.position))
                throw new PuzzleFailException(s.transform.name + " left the puzzle area");
        }

        if (spawner == null)
            return;

        foreach (GameObject obj in spawner.spawned)
        {
            if (obj != null && !bounds.Contains(obj.transform.position))
                throw new PuzzleFailException(obj.name + " left the puzzle area");
        }
    }

    /// <summary>Проверить решение. null = решено, иначе текст для игрока.</summary>
    public string Evaluate()
    {
        try
        {
            CheckBounds();
        }
        catch (PuzzleFailException e)
        {
            return e.Message;
        }

        CableSwap cables = GetComponent<CableSwap>();

        if (cables != null && !cables.IsSwapped)
            return "The cables are still in the wrong sockets.";

        foreach (IPuzzlePart part in GetComponents<IPuzzlePart>())
        {
            string problem = part.Check();

            if (problem != null)
                return problem;
        }

        foreach (PuzzleGoal goal in goals)
        {
            if (!IsGoalMet(goal))
            {
                return string.IsNullOrEmpty(goal.failMessage)
                    ? "Puzzle not solved: " + goal.objectName
                    : goal.failMessage;
            }
        }

        return null;
    }

    private bool IsGoalMet(PuzzleGoal goal)
    {
        GameObject obj = FindObject(goal.objectName);
        bool exists = obj != null && obj.activeInHierarchy;

        if (goal.requireCharged)
        {
            Battery battery = exists ? obj.GetComponentInChildren<Battery>() : null;

            if (battery == null || !battery.isCharged)
                return false;
        }

        switch (goal.type)
        {
            case GoalType.Touching:
                if (!exists || goal.target == null)
                    return false;

                Collider mine = obj.GetComponentInChildren<Collider>();
                Collider other = goal.target.GetComponentInChildren<Collider>();

                if (mine == null || other == null)
                    return false;

                // Честная физическая проверка: есть ли цель рядом с объектом (с допуском).
                // Габаритные коробки не годятся: у наклонной ленты (MeshCollider) коробка огромная.
                Bounds mb = mine.bounds;
                Collider[] hits = Physics.OverlapBox(
                    mb.center,
                    mb.extents + Vector3.one * goal.tolerance,
                    Quaternion.identity,
                    ~0,
                    QueryTriggerInteraction.Collide);

                foreach (Collider hit in hits)
                {
                    if (hit.transform == goal.target || hit.transform.IsChildOf(goal.target))
                        return true;
                }

                return false;

            case GoalType.OnConveyor:
                if (!exists)
                    return false;

                Rigidbody body = obj.GetComponent<Rigidbody>();

                if (body == null)
                    body = obj.GetComponentInChildren<Rigidbody>();

                float need = goal.value > 0f ? goal.value : 0.5f;
                bool onBelt = Conveyor.IsOnBelt(body);
                float ride = Conveyor.GetRideTime(body);
                // Если Target задан, лента определяется им (компонент Conveyor может висеть и на лифте)
                if (goal.target == null && (!onBelt || ride < need))
                    return false;

                // Под объектом (первое, что есть снизу) должна быть именно лента, а не лифт или полка
                Collider own = obj.GetComponentInChildren<Collider>();

                if (own == null)
                    return false;

                RaycastHit[] below = Physics.RaycastAll(own.bounds.center, Vector3.down,
                    own.bounds.extents.y + 0.3f, ~0, QueryTriggerInteraction.Ignore);

                float best = float.MaxValue;
                Collider under = null;

                foreach (RaycastHit h in below)
                {
                    if (h.transform.IsChildOf(obj.transform))
                        continue;

                    if (h.distance < best)
                    {
                        best = h.distance;
                        under = h.collider;
                    }
                }

                if (under == null)
                    return false;

                if (goal.target != null)
                    return under.transform == goal.target || under.transform.IsChildOf(goal.target);

                return under.GetComponentInParent<Conveyor>() != null;

            case GoalType.Removed:
                return !exists;

            case GoalType.AngleY:
                if (!exists)
                    return false;

                float delta = Mathf.DeltaAngle(obj.transform.eulerAngles.y, goal.value);
                return Mathf.Abs(delta) <= goal.tolerance;

            case GoalType.NearPosition:
                if (!exists || goal.target == null)
                    return false;

                float dx = obj.transform.position.x - goal.target.position.x;
                float dz = obj.transform.position.z - goal.target.position.z;
                return dx * dx + dz * dz <= goal.tolerance * goal.tolerance;
        }

        return false;
    }

    private bool failing;
    private string hazardFailure;

    public string HazardFailure { get { return hazardFailure; } }

    /// <summary>
    /// Объект головоломки коснулся ловушки. Если игрок запустил программу, она останавливается
    /// и попытка проваливается обычным путём (текст в Output, сброс комнаты). Если программы нет, сброс сразу.
    /// </summary>
    public void ReportHazard(string reason)
    {
        if (IsSolved || failing || hazardFailure != null)
            return;

        hazardFailure = reason;

        if (CodeExecutor.IsRunning)
        {
            if (CommandProcessor.Instance != null)
                CommandProcessor.Instance.CancelRun();
        }
        else
        {
            FailAndReset();
        }
    }

    /// <summary>Точка внутри зоны головоломки?</summary>
    public bool Contains(Vector3 point)
    {
        return area != null && area.bounds.Contains(point);
    }

    /// <summary>Провал от ловушки: реакция, пауза и сброс комнаты.</summary>
    public void FailAndReset()
    {
        if (failing || IsSolved)
            return;

        StartCoroutine(FailRoutine());
    }

    private System.Collections.IEnumerator FailRoutine()
    {
        failing = true;
        NotifyFailed();
        yield return new WaitForSeconds(resetDelayMilliseconds / 1000f);
        ResetState();
        failing = false;
    }

    /// <summary>Попытка провалена: вызвать реакции (реплика Леммы и т.п.).</summary>
    public void NotifyFailed()
    {
        AudioManager.Play("fail");
        onFailed.Invoke();
    }

    /// <summary>Головоломка решена: запомнить и запустить события (шлюз, свет и т.д.).</summary>
    public void Solve()
    {
        IsSolved = true;
        AudioManager.Play("solved");
        onSolved.Invoke();

        StoryBook.Room story = StoryBook.Get(name);

        if (story != null)
        {
            if (!string.IsNullOrEmpty(story.solvedDialogue))
                DialogueUI.GetOrCreate().Play(story.solvedDialogue);

            ObjectiveHUD.GetOrCreate().Set(story.afterSolved);
        }
    }
}
