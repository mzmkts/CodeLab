
using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public GameObject leftDoor;
    public GameObject rightDoor;

    private Vector3 leftDoorPos;
    private Vector3 rightDoorPos;


    private void Awake()
    {
        leftDoorPos = leftDoor.transform.localPosition;
        rightDoorPos = rightDoor.transform.localPosition;
    }

    public void Open()
    {
        StartCoroutine(OpenDoors());      
    }

    public void Close()
    {
        StartCoroutine(CloseDoors());
    }

    IEnumerator OpenDoors()
    {
        Vector3 leftTarget = leftDoorPos + (Vector3.left * 1.5f);
        Vector3 rightTarget = rightDoorPos + (Vector3.right * 1.5f);

        while (Vector3.Distance(leftDoor.transform.localPosition, leftTarget) > 0.01f || Vector3.Distance(rightDoor.transform.localPosition, rightTarget) > 0.01f)
        {
            leftDoor.transform.localPosition = Vector3.MoveTowards(leftDoor.transform.localPosition, leftTarget, 2f * Time.deltaTime);
            rightDoor.transform.localPosition = Vector3.MoveTowards(rightDoor.transform.localPosition, rightTarget, 2f * Time.deltaTime);

            yield return null;
        }
        leftDoor.transform.localPosition = leftTarget;
        rightDoor.transform.localPosition = rightTarget;
    }

    IEnumerator CloseDoors()
    {
        while (Vector3.Distance(leftDoor.transform.localPosition, leftDoorPos) > 0.01f || Vector3.Distance(rightDoor.transform.localPosition, rightDoorPos) > 0.01f)
        {
            leftDoor.transform.localPosition = Vector3.MoveTowards(leftDoor.transform.localPosition, leftDoorPos, 2f * Time.deltaTime);
            rightDoor.transform.localPosition = Vector3.MoveTowards(rightDoor.transform.localPosition, rightDoorPos, 2f * Time.deltaTime);

            yield return null;
        }
        leftDoor.transform.localPosition = leftDoorPos;
        rightDoor.transform.localPosition = rightDoorPos;
    }
}
