using UnityEngine;

public class ObjectTrigger : MonoBehaviour
{
    private DoorController doorController;

    private void Awake()
    {
        doorController = GetComponent<DoorController>();

        Debug.Log(doorController == null
            ? "DoorController NOT FOUND!"
            : "DoorController FOUND!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Object")) return;

        Battery battery = other.GetComponent<Battery>();

        if (battery == null || !battery.isCharged) return;

        // Внутри головоломки дверь открывает PuzzleZone (On Solved), и только после проверки всех условий
        if (PuzzleZone.Current != null)
            return;

        Debug.Log("Open Door");
        doorController.Open();
    }
}