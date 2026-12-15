using System;
using UnityEngine;

/// <summary>
/// Список записей: кто говорит + ключ (или точный текст) → аудиоклип.
/// Создаётся через Assets → Create → CodeLab → Voice Bank.
/// </summary>
[CreateAssetMenu(menuName = "CodeLab/Voice Bank", fileName = "VoiceBank")]
public class VoiceBank : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        [Tooltip("Ключ из текста: ЛЕММА: {b1_01} ... Можно оставить пустым и искать по тексту")]
        public string key;

        [Tooltip("Говорящий (ЛЕММА, ЭХО...). Нужен только для поиска по тексту; пусто = любой")]
        public string speaker;

        [Tooltip("Точный текст реплики, если ключа в тексте нет")]
        [TextArea(1, 3)] public string text;

        public AudioClip clip;

        [Range(0f, 1f)] public float volume = 1f;
    }

    public Entry[] entries = new Entry[0];

    /// <summary>Сначала ищет по ключу, потом по говорящему и точному тексту.</summary>
    public Entry Find(DialogueLine line)
    {
        if (line == null)
            return null;

        if (!string.IsNullOrEmpty(line.key))
        {
            foreach (Entry e in entries)
            {
                if (e != null && e.clip != null && string.Equals(e.key, line.key, StringComparison.OrdinalIgnoreCase))
                    return e;
            }
        }

        foreach (Entry e in entries)
        {
            if (e == null || e.clip == null || string.IsNullOrEmpty(e.text))
                continue;

            bool sameSpeaker = string.IsNullOrEmpty(e.speaker)
                || string.Equals(e.speaker, line.speaker, StringComparison.OrdinalIgnoreCase);

            if (sameSpeaker && string.Equals(e.text.Trim(), line.text.Trim(), StringComparison.Ordinal))
                return e;
        }

        return null;
    }
}
