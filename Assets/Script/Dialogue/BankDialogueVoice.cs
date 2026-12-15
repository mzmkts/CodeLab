using System;
using UnityEngine;

/// <summary>
/// Озвучка клипами из VoiceBank. У каждого говорящего может быть свой источник звука:
/// например, ЭХО звучит из потолка (3D), а ЛЕММА прямо в уши игроку (2D).
/// Для говорящего без своего источника используется Default Source.
/// Нет записи в банке — реплика просто идёт субтитрами.
/// </summary>
public class BankDialogueVoice : DialogueVoice
{
    [Serializable]
    public class SpeakerSource
    {
        [Tooltip("ЛЕММА, ЭХО, РЕН...")]
        public string speaker;

        [Tooltip("Источник звука. 3D-источник в сцене даёт звук из конкретного места")]
        public AudioSource source;
    }

    public VoiceBank bank;

    [Tooltip("Если пусто, создаётся сам: 2D-звук прямо в уши")]
    public AudioSource defaultSource;

    public SpeakerSource[] speakerSources = new SpeakerSource[0];

    private AudioSource active;

    private void Awake()
    {
        if (defaultSource == null)
        {
            defaultSource = gameObject.AddComponent<AudioSource>();
            defaultSource.playOnAwake = false;
            defaultSource.spatialBlend = 0f;
        }
    }

    public override float Play(DialogueLine line)
    {
        Stop();

        if (bank == null)
            return 0f;

        VoiceBank.Entry entry = bank.Find(line);

        if (entry == null)
            return 0f;

        AudioSource source = SourceFor(line.speaker);
        source.clip = entry.clip;
        source.volume = entry.volume;
        source.Play();
        active = source;

        return entry.clip.length;
    }

    public override void Stop()
    {
        if (active != null)
            active.Stop();

        active = null;
    }

    private AudioSource SourceFor(string speaker)
    {
        foreach (SpeakerSource s in speakerSources)
        {
            if (s != null && s.source != null
                && string.Equals(s.speaker, speaker, StringComparison.OrdinalIgnoreCase))
                return s.source;
        }

        return defaultSource;
    }
}
