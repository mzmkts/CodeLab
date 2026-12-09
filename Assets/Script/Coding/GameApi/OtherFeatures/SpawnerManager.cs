using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    public CodeExecutor code;
    public ObjectSpawner activeSpawner;

    private void Awake()
    {
        code = FindAnyObjectByType<CodeExecutor>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            code.SpawnChange(this);       
        }
    }
}
