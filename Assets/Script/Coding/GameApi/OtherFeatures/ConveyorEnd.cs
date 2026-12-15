using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Конец ленты (проём или заслонка): всё, что доехало, выключается, и вызывается On Arrived.
/// Например, On Arrived включает такой же ящик в начале ленты следующей комнаты.
/// Повесь на объект с Box Collider (Is Trigger) в конце ленты.
/// </summary>
public class ConveyorEnd : MonoBehaviour
{
    public bool hideObject = true;

    [Tooltip("Сколько секунд объект должен проехать по ленте. Если просто задел конец и упал, не считается")]
    public float minRideSeconds = 0.75f;

    public UnityEvent onArrived;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            return;

        Rigidbody body = other.attachedRigidbody;

        if (body == null || body.isKinematic)
            return;

        if (Conveyor.GetRideTime(body) < minRideSeconds)
            return;

        Conveyor.ClearRideTimes();

        if (hideObject)
            body.gameObject.SetActive(false);

        onArrived.Invoke();
    }
}
