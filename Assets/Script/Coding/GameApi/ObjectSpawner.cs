using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public Transform spawnPoint;

    /// <summary>Объекты, созданные игроком (нужны, чтобы убрать их при сбросе головоломки).</summary>
    public readonly List<GameObject> spawned = new List<GameObject>();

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
        spawned.Add(obj);

        return obj;
    }

    public void ClearSpawned()
    {
        foreach (GameObject obj in spawned)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawned.Clear();
    }
}
