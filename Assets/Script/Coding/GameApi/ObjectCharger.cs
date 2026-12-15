
using UnityEngine;

public class ObjectCharger : MonoBehaviour
{
    private Battery battery;

    private void OnTriggerEnter(Collider other)
    {
        Battery foundBattery = other.GetComponentInParent<Battery>();

        if (foundBattery != null)
        {
            battery = foundBattery;
            Debug.Log("BATTERY DETECTED!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Battery foundBattery = other.GetComponentInParent<Battery>();

        if (foundBattery != null && foundBattery == battery)
        {
            battery = null;
            Debug.Log("Battery removed");
        }
    }

    /// <summary>Сброс головоломки: забыть батарею, которая была рядом в прошлой попытке.</summary>
    public void ForgetBattery()
    {
        battery = null;
    }

    public void SetPower(bool state)
    {
        Debug.Log("SetPower: " + state);

        if (battery == null)
        {
            Collider trigger = GetComponent<Collider>();

            if (trigger == null)
            {
                Debug.LogError("Charger Collider not found!");
                return;
            }

            Collider[] hits = Physics.OverlapBox(
                trigger.bounds.center,
                trigger.bounds.extents,
                transform.rotation
            );

            foreach (Collider hit in hits)
            {
                Battery foundBattery =
                    hit.GetComponentInParent<Battery>();

                if (foundBattery != null)
                {
                    battery = foundBattery;
                    break;
                }
            }
        }

        if (battery == null)
        {
            Debug.LogError("Battery not found!");
            return;
        }

        battery.Charge(state);
    }
}
