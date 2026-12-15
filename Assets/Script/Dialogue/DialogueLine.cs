using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

/// <summary>Одна реплика: кто говорит, что, и сколько она висит на экране.</summary>
public class DialogueLine
{
    /// <summary>Ключ говорящего в верхнем регистре: ЛЕММА, ЭХО, РЕН, ХОЛЛ, СВОД...</summary>
    public string speaker;
    public string text;

    /// <summary>Ключ озвучки из текста: "ЛЕММА: {b1_01} Привет". Пусто, если не задан.</summary>
    public string key;

    /// <summary>Сколько секунд показывать. 0 = посчитать по длине текста.</summary>
    public float seconds;
}

/// <summary>
/// Разбор текста диалога. Формат — тот же, что в нарративном документе:
///
///   ЛЕММА: Добрый вечер, Оператор.
///   РЕН: Здесь никого нет.
///   ЭХО: …ждали | 1.5
///   ЛЕММА: {b1_01} Текст с ключом озвучки (ключ не показывается игроку)
///   # строка с решёткой — комментарий, пустые строки пропускаются
///
/// Необязательное " | 1.5" в конце задаёт время показа в секундах.
/// Строка без "ИМЯ:" в начале продолжает предыдущую реплику.
/// Чистый C# без Unity: можно проверять отдельно.
/// </summary>
public static class DialogueParser
{
    private static readonly Regex DurationRegex =
        new Regex(@"\|\s*(\d+(?:[.,]\d+)?)\s*$", RegexOptions.Compiled);

    // Имя говорящего: одно короткое слово без пробелов (допустимы скобки вокруг: [СВОД])
    private static readonly Regex SpeakerRegex =
        new Regex(@"^\s*(\[?[\p{L}\p{N}_\-]{1,16}\]?)\s*:\s*(.*)$", RegexOptions.Compiled);

    private static readonly Regex KeyRegex =
        new Regex(@"^\{\s*([^{}\s]{1,64})\s*\}\s*", RegexOptions.Compiled);

    public static List<DialogueLine> Parse(string script)
    {
        List<DialogueLine> lines = new List<DialogueLine>();

        if (string.IsNullOrEmpty(script))
            return lines;

        DialogueLine current = null;

        foreach (string raw in script.Replace("\r", "").Split('\n'))
        {
            string row = raw.Trim();

            if (row.Length == 0 || row.StartsWith("#"))
                continue;

            Match m = SpeakerRegex.Match(row);

            if (m.Success)
            {
                current = new DialogueLine
                {
                    speaker = m.Groups[1].Value.Trim().Trim('[', ']').ToUpperInvariant(),
                    text = m.Groups[2].Value.Trim()
                };

                lines.Add(current);
            }
            else if (current != null)
            {
                current.text += " " + row;
            }
            else
            {
                current = new DialogueLine { speaker = "", text = row };
                lines.Add(current);
            }
        }

        foreach (DialogueLine line in lines)
        {
            Match k = KeyRegex.Match(line.text);

            if (k.Success)
            {
                line.key = k.Groups[1].Value;
                line.text = line.text.Substring(k.Length);
            }

            Match d = DurationRegex.Match(line.text);

            if (d.Success)
            {
                line.seconds = float.Parse(
                    d.Groups[1].Value.Replace(',', '.'),
                    CultureInfo.InvariantCulture
                );

                line.text = line.text.Substring(0, d.Index).TrimEnd();
            }
        }

        lines.RemoveAll(l => l.text.Length == 0);

        return lines;
    }
}
