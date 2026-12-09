using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public Transform spawnPoint;

    public GameObject Spawn(GameObject prefab, string objectName, int index)
    {
        Vector3 direction = -spawnPoint.up;
        Vector3 position = spawnPoint.position + direction * index;

        GameObject obj = Instantiate(
            prefab,
            position,
            prefab.transform.rotation
        );

        obj.name = objectName;

        return obj;
    }
}
