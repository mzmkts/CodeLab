using TMPro;
using UnityEngine;

/// <summary>
/// Головоломка "Метки": три ящика, у каждого нужная метка. Игрок задаёт строки labelA, labelB, labelC.
/// Метка появляется на ящике; регистр и пробелы по краям не важны.
/// </summary>
public class LabelBoard : MonoBehaviour, IPuzzlePart
{
    [System.Serializable]
    public class Crate
    {
        public TMP_Text text;          // надпись на ящике
        public string wantedLabel;     // например "water"
        [HideInInspector] public string value = "";
    }

    public Crate[] crates = new Crate[3];

    public string Get(int i) => crates[i].value;

    public void Set(int i, string v)
    {
        crates[i].value = v ?? "";

        if (crates[i].text != null)
            crates[i].text.text = crates[i].value;
    }

    public void ResetPart()
    {
        for (int i = 0; i < crates.Length; i++)
            Set(i, "");
    }

    public string Check()
    {
        for (int i = 0; i < crates.Length; i++)
        {
            string got = crates[i].value.Trim();

            if (!string.Equals(got, crates[i].wantedLabel, System.StringComparison.OrdinalIgnoreCase))
                return "Crate " + (char)('A' + i) + " has the wrong label.";
        }

        return null;
    }
}
