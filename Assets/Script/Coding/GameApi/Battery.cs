using UnityEngine;

public class Battery : MonoBehaviour
{
    public bool isCharged = false;

    public void Charge(bool state)
    {
        isCharged = state;
        Debug.Log("Battery charged: " + state);
    }
}