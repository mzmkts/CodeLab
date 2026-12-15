using TMPro;
using UnityEngine;

/// <summary>
/// Головоломка "Имя": игрок записывает своё имя в переменную playerName.
/// Надпись появляется на стене (и на двери, если задана) и остаётся после решения.
/// </summary>
public class NameRegistry : MonoBehaviour, IPuzzlePart
{
    public TMP_Text wallText;
    public TMP_Text doorText;
    public int maxLength = 16;

    private string value = "";

    public string PlayerName
    {
        get => value;
        set
        {
            this.value = value ?? "";
            Show();
        }
    }

    private void Show()
    {
        if (wallText != null) wallText.text = value;
        if (doorText != null) doorText.text = value;
    }

    public void ResetPart()
    {
        value = "";
        Show();
    }

    public string Check()
    {
        string n = value.Trim();

        if (n.Length == 0)
            return "The registry is empty. Write your name into playerName.";

        if (n.Length > maxLength)
            return "The name is too long (max " + maxLength + ").";

        return null;
    }
}
