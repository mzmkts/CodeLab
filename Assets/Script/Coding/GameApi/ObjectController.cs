
using System;
using UnityEngine;
using UnityEngine.Accessibility;

public class ObjectController : MonoBehaviour
{
    public bool canCharge = false;

    private void QueueAction(Action action, bool waitForPhysics = false)
    {
        if (CommandProcessor.Instance == null)
            throw new Exception("CommandProcessor not found in scene!");

        CommandProcessor.Instance.Enqueue(action, waitForPhysics);
    }

    public void MoveForward(int distance)
    {
        QueueAction(() =>
        {
            transform.position += Vector3.forward * distance;
        }, true);
    }

    public void MoveBackward(int distance)
    {
        QueueAction(() =>
        {
            transform.position += Vector3.back * distance;
        }, true);
    }

    public void MoveRight(int distance)
    {
        QueueAction(() =>
        {
            transform.position += Vector3.right * distance;
        }, true);
    }

    public void MoveLeft(int distance)
    {
        QueueAction(() =>
        {
            transform.position += Vector3.left * distance;
        }, true);
    }

    public void MoveUp(int distance)
    {
        QueueAction(() =>
        {
            transform.position += Vector3.up * distance;
        }, true);
    }

    public void MoveDown(int distance)
    {
        QueueAction(() =>
        {
            transform.position += Vector3.down * distance;
        }, true);
    }

    public void RotateRight(int angle)
    {
        QueueAction(() =>
        {
            transform.Rotate(0, angle, 0);
        }, true);
    }

    public void RotateLeft(int angle)
    {
        QueueAction(() =>
        {
            transform.Rotate(0, -angle, 0);
        }, true);
    }
    public void RotateReset()
    {
        QueueAction(() =>
        {
            transform.Rotate(0, 0, 0);
        }, true);
    }

    public void SetGravity(bool state)
    {
        QueueAction(() =>
        {
            Rigidbody rb = GetComponent<Rigidbody>();

            if (rb == null)
                throw new Exception("Rigidbody not found on object!");

            rb.useGravity = state;
        });
    }

    public void SetPosition(int x, int y, int z)
    {
        QueueAction(() =>
        {
            transform.position += new Vector3(x, y, z);
        }, true);
    }

    public void SetScale(int x, int y, int z)
    {
        QueueAction(() =>
        {
            transform.localScale = new Vector3(x, y, z);
        }, true);
    }

    public void SetPower(bool state)
    {
        QueueAction(() =>
        {
            Debug.Log("SetPower called. CanCharge: " + canCharge);

            if (!canCharge)
            {
                Debug.LogError("Object cannot charge!");
                return;
            }

            ObjectCharger charger = GetComponent<ObjectCharger>();

            if (charger == null)
                throw new Exception("ObjectCharger not found!");

            charger.SetPower(state);
        });
    }

}
