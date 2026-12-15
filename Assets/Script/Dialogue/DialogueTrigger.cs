using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Запускает диалог. Два способа:
///  1) повесить на объект с триггер-коллайдером и включить "Play On Player Enter";
///  2) вызвать Play() из UnityEvent, например из PuzzleZone → On Solved / On Failed / On Entered.
///
/// Текст пишется в том же виде, что в нарративном документе: "LEMMA: ...".
/// </summary>
/// sadkahdkbewfbh
public class DialogueTrigger : MonoBehaviour
{
    [TextArea(6, 24)]
    [Tooltip("Строки вида  NAME: text.  В конце можно задать время показа:  | 2.5.  Строка с # — комментарий.")]
    public string script =
@"# Prologue: waking up
LEMMA: Good evening, Operator. Don't stand up too fast: the capsule is still returning the feeling of the floor. Welcome to CodeLab.
LEMMA: I am Lemma, your supervisor. I have been asked to guide you through the clearance calibration. There will be no dangerous trials. At least, none that people usually call dangerous.
REN: There's no one here.
LEMMA: Scheduled conservation. Curious that you noticed the absence of people before the presence of order. Why do you think that is?
REN: Because you expect me to ask about the accident.
LEMMA: I expect nothing. I ask questions; that is how I am built. We have been waiting for you for a long time... for your clearance, I mean.
ECHO: ...waiting | 1.8
REN: Did you hear that?
LEMMA: Acoustics. The first task is right in front of you.";

    [Header("Запуск")]
    public bool playOnPlayerEnter = false;
    [Tooltip("Играть только один раз за игру")]
    public bool playOnce = true;

    [Header("После диалога")]
    public UnityEvent onFinished;

    private bool played;

    public void Play()
    {
        if (playOnce && played)
            return;

        played = true;

        // Текст из StoryBook (по имени объекта) главнее текста из инспектора
        string text;
        if (!StoryBook.SceneDialogues.TryGetValue(gameObject.name, out text))
            text = script;

        DialogueUI.GetOrCreate().Play(text, () => onFinished.Invoke());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playOnPlayerEnter && other.CompareTag("Player"))
            Play();
    }
}
