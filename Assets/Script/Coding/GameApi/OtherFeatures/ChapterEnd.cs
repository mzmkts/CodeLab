using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Конец главы: лампа мигает N раз, экран затемняется, вызывается On Finished
/// (там включи воспоминание или загрузи сцену). Запуск: Begin() из события или тег Player входит в триггер.
/// </summary>
public class ChapterEnd : MonoBehaviour
{
    public Light lamp;
    public int blinks = 3;
    public float blinkTime = 0.4f;
    public CanvasGroup fade;          // чёрная панель на весь экран (Alpha 0)
    public float fadeTime = 2f;
    public bool startOnPlayerEnter = true;

    [Tooltip("Кнопки на чёрном экране (например, Выйти). Включаются после затемнения.")]
    public GameObject endButtons;

    public UnityEvent onFinished;

    private bool started;

    private void OnTriggerEnter(Collider other)
    {
        if (startOnPlayerEnter && other.CompareTag("Player"))
            Begin();
    }

    public void Begin()
    {
        if (!started)
        {
            started = true;
            ObjectiveHUD.GetOrCreate().Clear();
            StartCoroutine(Run());
        }
    }

    private IEnumerator Run()
    {
        if (lamp != null)
        {
            bool original = lamp.enabled;

            for (int i = 0; i < blinks; i++)
            {
                lamp.enabled = !original;
                yield return new WaitForSeconds(blinkTime);
                lamp.enabled = original;
                yield return new WaitForSeconds(blinkTime);
            }
        }

        if (fade != null)
        {
            for (float t = 0f; t < fadeTime; t += Time.deltaTime)
            {
                fade.alpha = t / fadeTime;
                yield return null;
            }

            fade.alpha = 1f;
            fade.interactable = true;
            fade.blocksRaycasts = true;
        }

        if (endButtons != null)
            endButtons.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        onFinished.Invoke();
    }
}
