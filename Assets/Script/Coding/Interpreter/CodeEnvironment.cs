
using System;
using System.Linq;
using UnityEngine;

public class CodeEnvironment
{
    private ObjectDatabase database;
    private SpawnerManager spawner;

    public CodeEnvironment(ObjectDatabase database, SpawnerManager spawner)
    {
        this.database = database;
        this.spawner = spawner;
    }

    public void CreateObject(string objectName, int count)
    {
        ObjectEntry entry = database.objects.Find(
            x => x.objectName == objectName
        );

        if (entry == null)
            throw new Exception("Object not found: " + objectName);

        if (count <= 0)
            throw new Exception("Count must be greater than zero!");

        if (count > entry.maxSpawn)
            throw new Exception("Spawn limit exceeded: " + entry.maxSpawn);

        if (spawner == null || spawner.activeSpawner == null)
            throw new Exception("Active spawner not found!");

        CommandProcessor.Instance.Enqueue(() =>
        {
            for (int i = 1; i <= entry.maxSpawn; i++)
            {
                GameObject oldObject = GameObject.Find(objectName + " " + i);

                if (oldObject != null)
                    GameObject.Destroy(oldObject);
            }
        }, true);

        for (int i = 1; i <= count; i++)
        {
            int index = i;

            CommandProcessor.Instance.Enqueue(() =>
            {
                spawner.activeSpawner.Spawn(
                    entry.prefab,
                    objectName + " " + index,
                    index
                );
            }, true);
        }
    }

    public void DeleteObject(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj == null)
            throw new Exception("Object not found: " + objectName);

        CommandProcessor.Instance.Enqueue(() =>
        {
            if (obj != null)
                GameObject.Destroy(obj);
        }, true);
    }

    public ObjectController GetObject(string objectName)
    {
        var objects = UnityEngine.Object.FindObjectsByType<ObjectController>(
            FindObjectsSortMode.None
        );

        var found = objects.FirstOrDefault(
            obj => obj.gameObject.name == objectName
        );

        if (found == null)
            throw new Exception("Object not found: " + objectName);

        return found;
    }
}
