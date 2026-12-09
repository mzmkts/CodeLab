using UnityEngine;
using System.Collections.Generic;
using System;

public class ObjectDatabase : MonoBehaviour
{
    public List<ObjectEntry> objects = new List<ObjectEntry>();
}

[Serializable]
public class ObjectEntry
{
    public string objectName;
    public GameObject prefab;
    public int maxSpawn = 3;
}