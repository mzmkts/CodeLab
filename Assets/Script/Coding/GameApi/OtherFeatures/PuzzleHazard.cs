using UnityEngine;

// Вешается на модели-ловушки (нужен Collider; можно обычный или Is Trigger).
// Если объект головоломки коснётся ловушки, попытка проваливается и комната начинается заново.
public class PuzzleHazard : MonoBehaviour
{
    [Tooltip("Тэг объектов головоломки (кубы, батареи и т.д.)")]
    public string puzzleObjectTag = "Object";

    private void OnCollisionEnter(Collision collision)
    {
        Touch(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        Touch(other);
    }

    private void Touch(Collider other)
    {
        if (!other.CompareTag(puzzleObjectTag))
            return;

        PuzzleZone zone = FindZone(other.transform.position);

        if (zone != null)
            zone.ReportHazard(other.name + " hit a hazard");
    }

    private static PuzzleZone FindZone(Vector3 point)
    {
        PuzzleZone current = PuzzleZone.Current;

        if (current != null && current.Contains(point))
            return current;

        foreach (PuzzleZone zone in FindObjectsByType<PuzzleZone>(FindObjectsSortMode.None))
            if (zone.Contains(point))
                return zone;

        return current;
    }
}
