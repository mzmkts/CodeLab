using UnityEngine;

/// <summary>
/// Общий вход озвучки. DialogueUI передаёт сюда каждую реплику (кто говорит, текст, ключ),
/// а наследник решает, как её озвучить: клипом из банка, FMOD, Wwise, TTS, чем угодно.
/// Чтобы сменить способ озвучки, достаточно заменить компонент на другой наследник.
/// </summary>
public abstract class DialogueVoice : MonoBehaviour
{
    /// <summary>
    /// Запустить озвучку реплики.
    /// Возвращает длину записи в секундах, или 0, если озвучки для этой реплики нет.
    /// </summary>
    public abstract float Play(DialogueLine line);

    /// <summary>Оборвать текущую запись.</summary>
    public abstract void Stop();
}
