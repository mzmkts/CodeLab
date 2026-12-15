using System.Collections;
using UnityEngine;

/// <summary>
/// Раздвижная дверь. Можно назначить обе створки или только одну (левую или правую).
/// Левая уезжает влево, правая вправо на openDistance (в осях родителя).
/// </summary>
public class DoorController : MonoBehaviour
{
    public GameObject leftDoor;
    public GameObject rightDoor;
    public float openDistance = 1.5f;
    public float speed = 2f;

    private Vector3 leftDoorPos;
    private Vector3 rightDoorPos;

    private void Awake()
    {
        if (leftDoor != null) leftDoorPos = leftDoor.transform.localPosition;
        if (rightDoor != null) rightDoorPos = rightDoor.transform.localPosition;
    }

    public void Open()
    {
        AudioManager.Play("door");
        StopAllCoroutines();
        StartCoroutine(MoveDoors(Vector3.left * openDistance, Vector3.right * openDistance));
    }

    public void Close()
    {
        StopAllCoroutines();
        StartCoroutine(MoveDoors(Vector3.zero, Vector3.zero));
    }

    private IEnumerator MoveDoors(Vector3 leftShift, Vector3 rightShift)
    {
        Vector3 leftTarget = leftDoorPos + leftShift;
        Vector3 rightTarget = rightDoorPos + rightShift;

        while (!Reached(leftDoor, leftTarget) || !Reached(rightDoor, rightTarget))
        {
            Step(leftDoor, leftTarget);
            Step(rightDoor, rightTarget);
            yield return null;
        }

        if (leftDoor != null) leftDoor.transform.localPosition = leftTarget;
        if (rightDoor != null) rightDoor.transform.localPosition = rightTarget;
    }

    private static bool Reached(GameObject door, Vector3 target)
    {
        return door == null || Vector3.Distance(door.transform.localPosition, target) <= 0.01f;
    }

    private void Step(GameObject door, Vector3 target)
    {
        if (door != null)
            door.transform.localPosition = Vector3.MoveTowards(door.transform.localPosition, target, speed * Time.deltaTime);
    }
}
