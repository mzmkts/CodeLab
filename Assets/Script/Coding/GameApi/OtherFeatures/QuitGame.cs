using UnityEngine;

/// <summary>Вызови Quit() из On Click кнопки. В редакторе останавливает Play, в билде закрывает игру.</summary>
public class QuitGame : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
