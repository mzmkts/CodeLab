using UnityEngine;

public class PlayerDoorController : MonoBehaviour
{
    private DoorController doorController;

    private void Awake()
    {
        doorController = GetComponent<DoorController>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.CompareTag("Player"))
        {
            doorController.Open();
        }
    }
}
