using UnityEngine;

public class PlayerTrigger : MonoBehaviour
{
    private DoorController doorController;

    private void Awake()
    {
        doorController = GetComponent<DoorController>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorController.Close();
        }
    }
}
