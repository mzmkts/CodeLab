using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Экран «Правила допуска»: слева на экране список команд, разрешённых в текущей головоломке.
/// Показывается, пока открыта панель кода (Tab). Текст берётся из PuzzleZone → Rules.
/// Интерфейс создаётся сам. Повесь на любой объект сцены (например, на Player)
/// и перетащи в поле Code Panel тот же объект CodePanel, что стоит в PanelControllers.
/// </summary>
public class RulesPanel : MonoBehaviour
{
    [Tooltip("Панель кода: правила видны, пока она открыта")]
    public GameObject codePanel;

    [Tooltip("Что писать, когда игрок не в комнате с головоломкой")]
    [TextArea(2, 6)]
    public string fallbackText = "No active task.";

    [Tooltip("Ширина панели справа (в пикселях эталона 1920x1080). Высота всегда на весь экран")]
    public float width = 400f;

    [Header("Размер текста")]
    [Tooltip("Заголовок")]
    public float titleSize = 24f;

    [Tooltip("Основной текст: максимальный размер (текст сам уменьшается, если не помещается)")]
    public float bodyMaxSize = 20f;

    [Tooltip("Основной текст: минимальный размер")]
    public float bodyMinSize = 14f;

    private CanvasGroup group;
    private TMP_Text titleText;
    private TMP_Text bodyText;
    private PuzzleZone shownZone;
    private bool shownOnce;
    private GameObject rulesCanvas;

    private void OnDestroy()
    {
        if (rulesCanvas != null)
            Destroy(rulesCanvas);
    }

    private void Awake()
    {
        BuildUI();
        group.alpha = 0f;
        group.gameObject.SetActive(false);
    }

    private void Update()
    {
        bool visible = codePanel != null && codePanel.activeInHierarchy;

        if (group.gameObject.activeSelf != visible)
            group.gameObject.SetActive(visible);

        if (!visible)
        {
            shownOnce = false;
            return;
        }

        if (!shownOnce || shownZone != PuzzleZone.Current)
            Refresh();

        group.alpha = Mathf.MoveTowards(group.alpha, 1f, 8f * Time.unscaledDeltaTime);
    }

    private void Refresh()
    {
        shownOnce = true;
        shownZone = PuzzleZone.Current;

        string overrideRules = shownZone != null ? StoryBook.RulesFor(shownZone.name) : null;

        if (overrideRules != null)
        {
            titleText.text = string.IsNullOrWhiteSpace(shownZone.rulesTitle) ? "ADMISSION RULES" : shownZone.rulesTitle;
            bodyText.text = overrideRules;
        }
        else if (shownZone != null && !string.IsNullOrWhiteSpace(shownZone.rules))
        {
            titleText.text = shownZone.rulesTitle;
            bodyText.text = shownZone.rules.Replace("\r", "");
        }
        else
        {
            titleText.text = "ADMISSION RULES";
            bodyText.text = fallbackText;
        }
    }

    private void BuildUI()
    {
        // Свой Canvas в корне сцены: внутри другого Canvas он стал бы вложенным и поехал
        GameObject canvasObject = new GameObject("RulesCanvas", typeof(Canvas), typeof(CanvasScaler));
        rulesCanvas = canvasObject;

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panelObject = new GameObject("Panel", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        panelObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = (RectTransform)panelObject.transform;
        // Правый край экрана, на всю высоту
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(width, 0f);

        Image bg = panelObject.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.7f);
        bg.raycastTarget = false;

        group = panelObject.GetComponent<CanvasGroup>();
        group.interactable = false;
        group.blocksRaycasts = false;

        titleText = CreateText("Title", rect, titleSize, FontStyles.Bold,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -80f), new Vector2(-24f, -24f));
        titleText.color = new Color(1f, 0.86f, 0.55f);

        bodyText = CreateText("Body", rect, bodyMaxSize, FontStyles.Normal,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 24f), new Vector2(-24f, -90f));
        bodyText.textWrappingMode = TextWrappingModes.Normal;
        bodyText.richText = true;
        bodyText.enableAutoSizing = true;
        bodyText.fontSizeMin = bodyMinSize;
        bodyText.fontSizeMax = bodyMaxSize;
        bodyText.color = new Color(0.9f, 0.95f, 1f);
    }

    private static TMP_Text CreateText(string objectName, RectTransform parent, float fontSize, FontStyles style,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform r = (RectTransform)go.transform;
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.offsetMin = offsetMin;
        r.offsetMax = offsetMax;

        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.fontSize = fontSize;
        t.fontStyle = style;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.raycastTarget = false;

        return t;
    }
}