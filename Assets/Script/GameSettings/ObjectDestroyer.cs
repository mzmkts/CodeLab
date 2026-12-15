using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    // Куда возвращается игрок, если упал
    private static readonly Vector3 respawnPoint = new Vector3(-1.45f, 1.8f, 12.36f);

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Object"))
        {
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc == null) cc = other.GetComponentInParent<CharacterController>();

            PlayerController pc = cc != null ? cc.GetComponent<PlayerController>() : null;

            if (pc != null)
            {
                pc.Respawn();
                return;
            }

            Transform root = cc != null ? cc.transform : other.transform;

            // CharacterController перебивает position, поэтому на время выключаем
            if (cc != null) cc.enabled = false;
            root.position = respawnPoint;
            Physics.SyncTransforms();
            if (cc != null) cc.enabled = true;
        }
    }
}
