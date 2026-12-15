using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Все звуки лежат в Assets/Resources/Audio, имя файла = имя звука (без расширения).
/// Ничего не нужно вешать на сцену: менеджер создаётся сам. Нет файла, значит звук просто не играет.
///
/// Используемые имена:
///   click      нажатие кнопок интерфейса
///   run        запуск кода
///   solved     головоломка решена
///   fail       провал
///   door       дверь
///   lift       лифт
///   conveyor   лента (зацикленный, включается через StartLoop/StopLoop)
///   step       один шаг (можно несколько: step1, step2, step3, выберется случайный)
///   ambient    фон помещения (зацикленный, играет всегда)
///   music      музыка (зацикленная, играет всегда)
/// Звук можно вызвать из любого UnityEvent: AudioManager.PlayEvent (строка = имя).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    private readonly Dictionary<string, AudioSource> loops = new Dictionary<string, AudioSource>();
    private AudioSource blipSource;
    private AudioSource sfx;
    private AudioSource music;
    private AudioSource ambient;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (Instance != null)
            return;

        GameObject go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        Instance = this;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        blipSource = gameObject.AddComponent<AudioSource>();
        blipSource.playOnAwake = false;

        music = MakeLoop("music");
        ambient = MakeLoop("ambient");
    }

    private AudioSource MakeLoop(string clipName)
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        src.clip = GetClip(clipName);

        if (src.clip != null)
            src.Play();

        return src;
    }

    private void Update()
    {
        // Громкость читаем из тех же настроек, что и меню паузы
        float fx = PlayerPrefs.GetFloat("vol_fx", 0.9f);
        float mus = PlayerPrefs.GetFloat("vol_music", 0.6f);

        sfx.volume = fx;
        blipSource.volume = fx * 0.7f;
        music.volume = mus * 0.6f;
        ambient.volume = fx * 0.5f;

        foreach (AudioSource s in loops.Values)
            s.volume = fx;

        // Клик по любой кнопке интерфейса
        if (Input.GetMouseButtonDown(0) && EventSystem.current != null)
        {
            PointerEventData data = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
            List<RaycastResult> hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, hits);

            foreach (RaycastResult r in hits)
            {
                if (r.gameObject.GetComponentInParent<Button>() != null)
                {
                    Play("click");
                    break;
                }
            }
        }
    }

    private AudioClip GetClip(string clipName)
    {
        AudioClip clip;

        if (cache.TryGetValue(clipName, out clip))
            return clip;

        clip = Resources.Load<AudioClip>("Audio/" + clipName);
        cache[clipName] = clip;
        return clip;
    }

    /// <summary>Сыграть звук один раз. Для "step" берёт случайный из step, step1, step2...</summary>
    public static void Play(string clipName, float volume = 1f)
    {
        if (Instance == null)
            return;

        AudioClip clip = Instance.GetClip(clipName);

        if (clip == null)
        {
            for (int i = 1; i <= 6 && clip == null; i++)
            {
                // варианты: name1, name2... берём случайный из существующих
                string variant = clipName + Random.Range(1, 7);
                clip = Instance.GetClip(variant);
            }
        }

        if (clip != null)
            Instance.sfx.PlayOneShot(clip, volume);
    }

    /// <summary>Короткий «голосовой» звук при печати текста. У каждого персонажа свой тембр (blip_lemma, blip_ren, blip_echo).</summary>
    public static void Blip(string speaker)
    {
        if (Instance == null)
            return;

        AudioClip clip = Instance.GetClip("blip_" + (speaker ?? "").ToLower());

        if (clip == null)
            clip = Instance.GetClip("blip");

        if (clip == null)
            return;

        Instance.blipSource.pitch = Random.Range(0.8f, 1.3f);
        Instance.blipSource.PlayOneShot(clip);
    }

    public static void StartLoop(string clipName)
    {
        if (Instance == null || Instance.loops.ContainsKey(clipName))
            return;

        AudioClip clip = Instance.GetClip(clipName);

        if (clip == null)
            return;

        AudioSource src = Instance.gameObject.AddComponent<AudioSource>();
        src.clip = clip;
        src.loop = true;
        src.Play();
        Instance.loops[clipName] = src;
    }

    public static void StopLoop(string clipName)
    {
        if (Instance == null)
            return;

        AudioSource src;

        if (Instance.loops.TryGetValue(clipName, out src))
        {
            Destroy(src);
            Instance.loops.Remove(clipName);
        }
    }

    /// <summary>Для UnityEvent в Inspector (в поле строки пиши имя звука).</summary>
    public void PlayEvent(string clipName)
    {
        Play(clipName);
    }
}
