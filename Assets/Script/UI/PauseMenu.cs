using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Вешается на PausePanel (тот объект, который включает PanelControllers по Esc).
public class PauseMenu : MonoBehaviour
{
    [Header("Панели")]
    public PanelControllers panels;      // объект Player с PanelControllers
    public GameObject settingsPanel;
    public GameObject quitPanel;

    [Header("Настройки (всё необязательно)")]
    public Slider masterVolume;          // 0..1
    public Slider musicVolume;           // 0..1, пока только сохраняется
    public Slider effectsVolume;         // 0..1, пока только сохраняется
    public Toggle fullscreen;
    public Toggle vsync;
    public TMP_Dropdown quality;

    const string KMaster = "vol_master", KMusic = "vol_music", KFx = "vol_fx",
                 KFull = "fullscreen", KVsync = "vsync", KQuality = "quality";

    // Применить сохранённые настройки при старте игры
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplySaved()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(KMaster, 0.8f);
        QualitySettings.vSyncCount = PlayerPrefs.GetInt(KVsync, 1);
        if (PlayerPrefs.HasKey(KQuality))
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt(KQuality), true);
        if (PlayerPrefs.HasKey(KFull)) Screen.fullScreen = PlayerPrefs.GetInt(KFull) == 1;
    }

    void OnEnable()
    {
        Time.timeScale = 0f;
        if (settingsPanel) settingsPanel.SetActive(false);
        if (quitPanel) quitPanel.SetActive(false);
        LoadUi();
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }

    void LoadUi()
    {
        if (masterVolume) { masterVolume.SetValueWithoutNotify(PlayerPrefs.GetFloat(KMaster, 0.8f)); masterVolume.onValueChanged.RemoveAllListeners(); masterVolume.onValueChanged.AddListener(v => { AudioListener.volume = v; PlayerPrefs.SetFloat(KMaster, v); }); }
        if (musicVolume)  { musicVolume.SetValueWithoutNotify(PlayerPrefs.GetFloat(KMusic, 0.6f)); musicVolume.onValueChanged.RemoveAllListeners(); musicVolume.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KMusic, v)); }
        if (effectsVolume){ effectsVolume.SetValueWithoutNotify(PlayerPrefs.GetFloat(KFx, 0.9f)); effectsVolume.onValueChanged.RemoveAllListeners(); effectsVolume.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KFx, v)); }
        if (fullscreen)   { fullscreen.SetIsOnWithoutNotify(Screen.fullScreen); fullscreen.onValueChanged.RemoveAllListeners(); fullscreen.onValueChanged.AddListener(v => { Screen.fullScreen = v; PlayerPrefs.SetInt(KFull, v ? 1 : 0); }); }
        if (vsync)        { vsync.SetIsOnWithoutNotify(QualitySettings.vSyncCount > 0); vsync.onValueChanged.RemoveAllListeners(); vsync.onValueChanged.AddListener(v => { QualitySettings.vSyncCount = v ? 1 : 0; PlayerPrefs.SetInt(KVsync, v ? 1 : 0); }); }
        if (quality)
        {
            quality.onValueChanged.RemoveAllListeners();
            quality.ClearOptions();
            quality.AddOptions(new System.Collections.Generic.List<string>(QualitySettings.names));
            quality.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
            quality.onValueChanged.AddListener(i => { QualitySettings.SetQualityLevel(i, true); PlayerPrefs.SetInt(KQuality, i); });
        }
    }

    // ---- Кнопки ----
    public void Resume() { if (panels) panels.ClosePause(); else gameObject.SetActive(false); }
    public void OpenSettings() { if (settingsPanel) settingsPanel.SetActive(true); }
    public void CloseSettings() { PlayerPrefs.Save(); if (settingsPanel) settingsPanel.SetActive(false); }
    public void OpenQuit() { if (quitPanel) quitPanel.SetActive(true); }
    public void CloseQuit() { if (quitPanel) quitPanel.SetActive(false); }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
