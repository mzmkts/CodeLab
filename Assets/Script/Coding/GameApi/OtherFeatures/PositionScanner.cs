using System.Globalization;
using UnityEngine;
using TMPro;

/// <summary>
/// Показывает над объектом его имя и координаты, пока игрок смотрит на него.
/// Подпись плавно появляется и исчезает, всегда повёрнута к камере
/// и сохраняет читаемый размер на любом расстоянии.
/// </summary>
public class PositionScanner : MonoBehaviour
{
    [Header("Ссылки")]
    public Camera playerCamera;
    public TextMeshProUGUI positionText;

    [Header("Сканирование")]
    public float scanDistance = 10f;

    [Header("Подпись")]
    [Tooltip("Если пусто, показывается имя объекта в сцене (например, Cube 1)")]
    public string displayName = "";
    [Tooltip("Насколько выше верхней границы объекта висит подпись")]
    public float heightAboveObject = 0.2f;
    [Tooltip("Скорость появления и исчезновения")]
    public float fadeSpeed = 8f;
    public bool outline = true;

    [Header("Размер")]
    public bool scaleWithDistance = true;
    [Tooltip("На этом расстоянии подпись имеет исходный размер")]
    public float referenceDistance = 5f;
    [Tooltip("Минимальный и максимальный множитель размера")]
    public Vector2 scaleRange = new Vector2(0.6f, 1.5f);

    [Header("Цвета")]
    public Color nameColor = Color.white;
    public Color xColor = new Color(1f, 0.42f, 0.42f);
    public Color yColor = new Color(0.45f, 0.90f, 0.50f);
    public Color zColor = new Color(0.42f, 0.65f, 1f);

    private Collider objectCollider;
    private Vector3 baseScale;

    private string nameHex, xHex, yHex, zHex;

    // Чтобы не пересобирать строку каждый кадр, обновляем текст только при изменении
    private Vector3Int lastShown = new Vector3Int(int.MinValue, 0, 0);
    private string lastName;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        objectCollider = GetComponentInChildren<Collider>();

        nameHex = ColorUtility.ToHtmlStringRGB(nameColor);
        xHex = ColorUtility.ToHtmlStringRGB(xColor);
        yHex = ColorUtility.ToHtmlStringRGB(yColor);
        zHex = ColorUtility.ToHtmlStringRGB(zColor);

        baseScale = positionText.transform.localScale;

        positionText.richText = true;

        // Низ подписи прикреплён к точке над объектом: текст растёт только вверх
        // и не уходит внутрь блока, сколько бы строк ни было и каким бы ни был масштаб
        positionText.rectTransform.pivot = new Vector2(0.5f, 0f);
        positionText.alignment = TextAlignmentOptions.Bottom;

        if (outline)
        {
            positionText.outlineWidth = 0.2f;
            positionText.outlineColor = new Color32(0, 0, 0, 230);
        }

        positionText.alpha = 0f;
        positionText.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (positionText != null)
            positionText.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (playerCamera == null || positionText == null)
            return;

        bool isLooking = IsPlayerLooking();

        positionText.alpha = Mathf.MoveTowards(
            positionText.alpha,
            isLooking ? 1f : 0f,
            fadeSpeed * Time.deltaTime
        );

        bool visible = isLooking || positionText.alpha > 0.001f;

        if (positionText.gameObject.activeSelf != visible)
            positionText.gameObject.SetActive(visible);

        if (!visible)
            return;

        UpdateLabelTransform();
        UpdateLabelText();
    }

    private bool IsPlayerLooking()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, scanDistance))
            return false;

        // Учитываем и дочерние коллайдеры объекта
        return hit.transform == transform || hit.transform.IsChildOf(transform);
    }

    private void UpdateLabelTransform()
    {
        Vector3 labelPosition;

        if (objectCollider != null)
        {
            Bounds b = objectCollider.bounds;
            labelPosition = new Vector3(b.center.x, b.max.y + heightAboveObject, b.center.z);
        }
        else
        {
            labelPosition = transform.position + Vector3.up * 2f;
        }

        Transform label = positionText.transform;

        label.position = labelPosition;

        // Параллельно экрану камеры: текст не перекашивается при взгляде сбоку
        label.rotation = playerCamera.transform.rotation;

        if (scaleWithDistance)
        {
            float distance = Vector3.Distance(playerCamera.transform.position, labelPosition);
            float k = Mathf.Clamp(distance / referenceDistance, scaleRange.x, scaleRange.y);

            label.localScale = baseScale * k;
        }
    }

    private void UpdateLabelText()
    {
        Vector3 p = transform.position;

        // Координаты с точностью до 0.1; через целые числа, чтобы не было "-0.0"
        Vector3Int shown = new Vector3Int(
            Mathf.RoundToInt(p.x * 10f),
            Mathf.RoundToInt(p.y * 10f),
            Mathf.RoundToInt(p.z * 10f)
        );

        string objectName = string.IsNullOrEmpty(displayName) ? gameObject.name : displayName;

        if (shown == lastShown && objectName == lastName)
            return;

        lastShown = shown;
        lastName = objectName;

        positionText.text =
            $"<size=130%><b><color=#{nameHex}>{objectName}</color></b></size>\n" +
            "<size=85%><mspace=0.6em>" +
            $"<color=#{xHex}><b>X</b></color> {Format(shown.x)}\n" +
            $"<color=#{yHex}><b>Y</b></color> {Format(shown.y)}\n" +
            $"<color=#{zHex}><b>Z</b></color> {Format(shown.z)}" +
            "</mspace></size>";
    }

    // Точка вместо запятой в любой локали (как в коде игрока), выравнивание по правому краю
    private static string Format(int tenths)
    {
        return (tenths / 10f).ToString("F1", CultureInfo.InvariantCulture).PadLeft(6);
    }
}