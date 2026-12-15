using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Субтитры для Леммы, Эхо, Холл и остальных. Линейные диалоги без выбора реплик.
/// Если в сцене нет своего интерфейса, он создаётся сам: ничего настраивать не нужно.
///
/// Использование:  DialogueUI.GetOrCreate().Play("ЛЕММА: Добрый вечер, Оператор.");
/// Реплики, запущенные во время показа другой, встают в очередь.
/// </summary>
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("Необязательно: свои объекты UI. Если пусто, интерфейс создаётся сам")]
    public CanvasGroup panel;
    public TMP_Text speakerText;
    public TMP_Text lineText;

    [Header("Озвучка (необязательно)")]
    [Tooltip("Если пусто, ищется любой DialogueVoice в сцене. Нет озвучки — просто субтитры")]
    public DialogueVoice voice;

    [Header("Темп")]
    [Tooltip("Скорость появления текста, символов в секунду (0 = сразу весь текст)")]
    public float typeSpeed = 50f;
    [Tooltip("Скорость чтения для расчёта времени показа, символов в секунду")]
    public float readSpeed = 15f;
    public float minSeconds = 1.6f;
    public float pauseBetweenLines = 0.35f;
    public float fadeSpeed = 6f;

    private class Item
    {
        public DialogueLine line;
        public Action onDone;
    }

    private struct SpeakerStyle
    {
        public string display;
        public Color color;
        public bool italic;
        public float alpha;
    }

    private static readonly Dictionary<string, SpeakerStyle> Styles = new Dictionary<string, SpeakerStyle>
    {
        { "ЛЕММА", new SpeakerStyle { display = "Лемма", color = new Color(1f, 0.86f, 0.55f), alpha = 1f } },
        { "ЭХО",   new SpeakerStyle { display = "Эхо",   color = new Color(0.60f, 0.90f, 1f), italic = true, alpha = 0.8f } },
        { "РЕН",   new SpeakerStyle { display = "Рен",   color = Color.white, alpha = 1f } },
        { "ХОЛЛ",  new SpeakerStyle { display = "Холл",  color = new Color(0.78f, 0.80f, 0.90f), alpha = 1f } },
        { "СВОД",  new SpeakerStyle { display = "Свод",  color = new Color(1f, 0.45f, 0.45f), alpha = 1f } },

        // Английские имена (игра будет на английском)
        { "LEMMA", new SpeakerStyle { display = "Lemma", color = new Color(1f, 0.86f, 0.55f), alpha = 1f } },
        { "ECHO",  new SpeakerStyle { display = "Echo",  color = new Color(0.60f, 0.90f, 1f), italic = true, alpha = 0.8f } },
        { "REN",   new SpeakerStyle { display = "Ren",   color = Color.white, alpha = 1f } },
        { "HALL",  new SpeakerStyle { display = "Hall",  color = new Color(0.78f, 0.80f, 0.90f), alpha = 1f } },
        { "VAULT", new SpeakerStyle { display = "Vault", color = new Color(1f, 0.45f, 0.45f), alpha = 1f } },
    };

    private readonly Queue<Item> queue = new Queue<Item>();
    private Coroutine runner;

    public bool IsPlaying
    {
        get { return runner != null; }
    }

    /// <summary>Найти интерфейс диалогов или создать новый.</summary>
    public static DialogueUI GetOrCreate()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("DialogueUI");
            go.AddComponent<DialogueUI>();
        }

        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (voice == null)
            voice = FindFirstObjectByType<DialogueVoice>();

        if (panel == null || speakerText == null || lineText == null)
            BuildUI();

        panel.alpha = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // ------------------------------------------------------------------
    // Запуск
    // ------------------------------------------------------------------

    /// <summary>Показать диалог из текста вида "ЛЕММА: ...". onDone вызывается после последней реплики.</summary>
    public void Play(string script, Action onDone = null)
    {
        Play(DialogueParser.Parse(script), onDone);
    }

    public void Play(List<DialogueLine> lines, Action onDone = null)
    {
        if (lines == null || lines.Count == 0)
        {
            if (onDone != null)
                onDone();

            return;
        }

        for (int i = 0; i < lines.Count; i++)
        {
            queue.Enqueue(new Item
            {
                line = lines[i],
                onDone = i == lines.Count - 1 ? onDone : null
            });
        }

        if (runner == null)
            runner = StartCoroutine(Run());
    }

    /// <summary>Убрать всё: и текущую реплику, и очередь.</summary>
    public void Clear()
    {
        queue.Clear();

        if (runner != null)
        {
            StopCoroutine(runner);
            runner = null;
        }

        if (voice != null)
            voice.Stop();

        panel.alpha = 0f;
    }

    // ------------------------------------------------------------------
    // Показ
    // ------------------------------------------------------------------

    private IEnumerator Run()
    {
        while (queue.Count > 0)
        {
            Item item = queue.Dequeue();

            yield return Show(item.line);

            if (item.onDone != null)
                item.onDone();

            if (queue.Count > 0)
                yield return new WaitForSeconds(pauseBetweenLines);
        }

        // Очередь кончилась: гасим панель
        while (panel.alpha > 0f)
        {
            panel.alpha = Mathf.MoveTowards(panel.alpha, 0f, fadeSpeed * Time.deltaTime);
            yield return null;
        }

        runner = null;
    }

    private IEnumerator Show(DialogueLine line)
    {
        SpeakerStyle style;

        if (!Styles.TryGetValue(line.speaker, out style))
        {
            style = new SpeakerStyle
            {
                display = string.IsNullOrEmpty(line.speaker) ? "" : line.speaker,
                color = Color.white,
                alpha = 1f
            };
        }

        speakerText.text = style.display;
        speakerText.color = style.color;

        lineText.text = line.text;
        lineText.fontStyle = style.italic ? FontStyles.Italic : FontStyles.Normal;
        lineText.alpha = style.alpha;
        lineText.ForceMeshUpdate();

        int total = lineText.textInfo.characterCount;
        float seconds = line.seconds > 0f ? line.seconds : Mathf.Max(minSeconds, total / readSpeed);

        // Озвучка: реплика длится как минимум столько же, сколько звучит запись
        float voiceLength = voice != null ? voice.Play(line) : 0f;

        if (voiceLength > 0f)
            seconds = Mathf.Max(line.seconds > 0f ? line.seconds : 0f, voiceLength + 0.3f);

        // Текст успевает напечататься до конца записи
        float speed = typeSpeed;

        if (voiceLength > 0f && speed > 0f)
            speed = Mathf.Max(speed, total / (voiceLength * 0.9f));

        lineText.maxVisibleCharacters = speed > 0f ? 0 : total;

        // Появление панели
        while (panel.alpha < 1f)
        {
            panel.alpha = Mathf.MoveTowards(panel.alpha, 1f, fadeSpeed * Time.deltaTime);
            yield return null;
        }

        // Печать текста
        float elapsed = 0f;

int lastShown = 0;
        int sinceBlip = 0;

        while (speed > 0f && lineText.maxVisibleCharacters < total)
        {
            elapsed += Time.deltaTime;
            lineText.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(elapsed * speed));

            // «Речь»: звук на каждую вторую видимую букву (если нет настоящей озвучки)
            if (voiceLength <= 0f)
            {
                while (lastShown < lineText.maxVisibleCharacters)
                {
                    char c = lineText.textInfo.characterInfo[lastShown].character;
                    lastShown++;

                    if (char.IsLetterOrDigit(c) && ++sinceBlip % 2 == 0)
                        AudioManager.Blip(line.speaker);
                }
            }

            yield return null;
        }

        lineText.maxVisibleCharacters = total;

        // Время на чтение считаем от начала показа реплики
        float remaining = seconds - elapsed;

        if (remaining > 0f)
            yield return new WaitForSeconds(remaining);
    }

    // ------------------------------------------------------------------
    // Автосборка интерфейса
    // ------------------------------------------------------------------

    private void BuildUI()
    {
        Canvas canvas = gameObject.GetComponent<Canvas>();

        if (canvas == null)
            canvas = gameObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Панель: низ по центру экрана
        GameObject panelObject = new GameObject("Panel", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        panelObject.transform.SetParent(transform, false);

        RectTransform panelRect = (RectTransform)panelObject.transform;
        panelRect.anchorMin = new Vector2(0.5f, 0f);
        panelRect.anchorMax = new Vector2(0.5f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.anchoredPosition = new Vector2(20f, 50f); // +20: центр между терминалом (480) и правилами (440)
        panelRect.sizeDelta = new Vector2(840f, 120f);

        Image background = panelObject.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.65f);
        background.raycastTarget = false;

        panel = panelObject.GetComponent<CanvasGroup>();
        panel.interactable = false;
        panel.blocksRaycasts = false;

        speakerText = CreateText("Speaker", panelRect, 20f, FontStyles.Bold,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -38f), new Vector2(-20f, -8f));

        lineText = CreateText("Line", panelRect, 24f, FontStyles.Normal,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(20f, 10f), new Vector2(-20f, -40f));

        lineText.textWrappingMode = TextWrappingModes.Normal;
    }

    private static TMP_Text CreateText(string objectName, RectTransform parent, float size, FontStyles style,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.raycastTarget = false;
        text.richText = true;

        return text;
    }
}
