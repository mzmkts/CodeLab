using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Подсказка "Текущая задача" сверху по центру. Создаётся сама, в сцене ничего настраивать не нужно.
/// ObjectiveHUD.GetOrCreate().Set("текст") показывает задачу, Clear() прячет.
/// </summary>
public class ObjectiveHUD : MonoBehaviour
{
    public static ObjectiveHUD Instance { get; private set; }

    private CanvasGroup group;
    private TMP_Text label;
    private Coroutine fading;
    private TMP_Text hint;
    private CanvasGroup hintGroup;
    private PanelControllers panels;

    public static ObjectiveHUD GetOrCreate()
    {
        if (Instance == null)
            new GameObject("ObjectiveHUD").AddComponent<ObjectiveHUD>();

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
        Build();
        group.alpha = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        group = gameObject.AddComponent<CanvasGroup>();
        group.interactable = false;
        group.blocksRaycasts = false;

        GameObject box = new GameObject("Box", typeof(RectTransform), typeof(Image));
        box.transform.SetParent(transform, false);
        RectTransform r = box.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
        r.pivot = new Vector2(0.5f, 1f);
        r.anchoredPosition = new Vector2(0f, -28f);
        r.sizeDelta = new Vector2(720f, 64f);
        box.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
        box.GetComponent<Image>().raycastTarget = false;

        GameObject t = new GameObject("Text", typeof(RectTransform));
        t.transform.SetParent(box.transform, false);
        RectTransform tr = t.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(20f, 6f);
        tr.offsetMax = new Vector2(-20f, -6f);

        // Подсказка про Tab под панелью задачи
        GameObject hintObject = new GameObject("TabHint", typeof(RectTransform), typeof(CanvasGroup));
        hintObject.transform.SetParent(box.transform, false);
        RectTransform hr = hintObject.GetComponent<RectTransform>();
        hr.anchorMin = new Vector2(0f, 0f);
        hr.anchorMax = new Vector2(1f, 0f);
        hr.pivot = new Vector2(0.5f, 1f);
        hr.anchoredPosition = new Vector2(0f, -6f);
        hr.sizeDelta = new Vector2(0f, 36f);
        hintGroup = hintObject.GetComponent<CanvasGroup>();
        hintGroup.alpha = 0f;
        hint = hintObject.AddComponent<TextMeshProUGUI>();
        hint.text = "Press <b><color=#FFD27A>TAB</color></b> to open the code editor";
        hint.fontSize = 22;
        hint.alignment = TextAlignmentOptions.Center;
        hint.color = new Color(1f, 1f, 1f, 0.9f);
        hint.raycastTarget = false;

        label = t.AddComponent<TextMeshProUGUI>();
        label.fontSize = 26;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
    }

    private void Update()
    {
        if (panels == null)
            panels = FindFirstObjectByType<PanelControllers>();

        // Показываем подсказку, пока игрок в комнате с нерешённой головоломкой и редактор закрыт
        PuzzleZone zone = PuzzleZone.Current;
        bool editorOpen = panels != null && panels.codePanel != null && panels.codePanel.activeSelf;
        bool show = group.alpha > 0.5f && zone != null && !zone.IsSolved && !editorOpen;

        hintGroup.alpha = Mathf.MoveTowards(hintGroup.alpha, show ? 1f : 0f, Time.unscaledDeltaTime * 4f);
    }

    public void Set(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Clear();
            return;
        }

        label.text = "<size=70%><color=#FFD27A>CURRENT TASK</color></size>\n" + text;
        Fade(1f);
    }

    public void Clear() => Fade(0f);

    private void Fade(float target)
    {
        if (fading != null)
            StopCoroutine(fading);

        fading = StartCoroutine(FadeTo(target));
    }

    private IEnumerator FadeTo(float target)
    {
        while (!Mathf.Approximately(group.alpha, target))
        {
            group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime * 3f);
            yield return null;
        }
    }
}
