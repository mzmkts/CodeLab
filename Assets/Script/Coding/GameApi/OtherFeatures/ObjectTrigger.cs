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

        Debug.Log("Open Door");
        doorController.Open();
    }
}