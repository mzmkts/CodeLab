using System;
using System.Collections;
using UnityEngine;

public class ObjectController : MonoBehaviour
{
    public bool canCharge = false;
    public float moveSpeed = 3f;
    public float rotateSpeed = 45f;
    public float scaleSpeed = 3f;

    // Код игрока работает в фоновом потоке, поэтому здесь нельзя трогать Unity API напрямую:
    // всё, что касается объектов сцены, выполняется в главном потоке через CommandProcessor,
    // а вызывающий поток ждёт окончания команды.


    private static CommandProcessor Processor
    {
        get
        {
            CommandProcessor processor = CommandProcessor.Instance;

            if (ReferenceEquals(processor, null))
                throw new Exception("CommandProcessor not found in scene!");

            return processor;
        }
    }

    /// <summary>Команда-корутина. Сюда же потом встают анимации: просто yield return внутри routine.</summary>
    private void Run(Func<IEnumerator> routine)
    {
        Processor.Run(routine);
    }

    /// <summary>Мгновенное действие без ожидания.</summary>
    private void RunNow(Action action)
    {
        Processor.RunNow(action);
    }

    /// <summary>Действие, после которого ждём, пока физика обработает новое положение.</summary>
    private void RunAndSettle(Action action)
    {
        Run(() => SettleRoutine(action));
    }

    private static IEnumerator SettleRoutine(Action action)
    {
        action();
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();
    }

    public void MoveForward(int distance) { Run(() => MoveRoutine(Vector3.forward * distance)); }
    public void MoveBackward(int distance) { Run(() => MoveRoutine(Vector3.back * distance)); }
    public void MoveRight(int distance) { Run(() => MoveRoutine(Vector3.right * distance)); }
    public void MoveLeft(int distance) { Run(() => MoveRoutine(Vector3.left * distance)); }
    public void MoveUp(int distance) { Run(() => MoveRoutine(Vector3.up * distance)); }
    public void MoveDown(int distance) { Run(() => MoveRoutine(Vector3.down * distance)); }

    public void RotateRight(int angle) { Run(() => RotateRoutine(angle)); }
    public void RotateLeft(int angle) { Run(() => RotateRoutine(-angle)); }

    public void TiltForward(int angle) { Run(() => RotateRoutine(angle, Vector3.right)); }
    public void TiltBack(int angle) { Run(() => RotateRoutine(-angle, Vector3.right)); }
    public void TiltLeft(int angle) { Run(() => RotateRoutine(angle, Vector3.forward)); }
    public void TiltRight(int angle) { Run(() => RotateRoutine(-angle, Vector3.forward)); }

    public void RotateReset()
    {
        // TODO(баг): Rotate(0, 0, 0) ничего не делает, сброс поворота не работает
        RunAndSettle(() => transform.Rotate(0, 0, 0));
    }

    public void SetGravity(bool state)
    {
        RunNow(() =>
        {
            Rigidbody rb = GetComponent<Rigidbody>();

            if (rb == null)
                throw new Exception("Rigidbody not found on object!");

            rb.useGravity = state;
        });
    }

    public void SetPosition(int x, int y, int z)
    {
        // TODO(баг): "+=" прибавляет к позиции, а не задаёт её
        RunAndSettle(() => transform.position += new Vector3(x, y, z));
    }

    public void SetScale(int x, int y, int z)
    {
        Run(() => ScaleRoutine(new Vector3(x, y, z)));
    }

    public void SetPower(bool state)
    {
        RunNow(() =>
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
    private void PlayMoveSound()
    {
        AudioManager.Play(name.ToLower().Contains("lift") ? "lift" : "move", 0.8f);
    }

    private IEnumerator MoveRoutine(Vector3 delta)
    {
        PlayMoveSound();
        // Старт и цель считаем здесь, в момент выполнения команды, а не при вызове
        Vector3 start = transform.position;
        Vector3 target = start + delta;
        Rigidbody rb = GetComponent<Rigidbody>();

        float duration = moveSpeed > 0f ? delta.magnitude / moveSpeed : 0f;
        float t = 0f;

        while (t < duration)
        {
            if (this == null) yield break;   // объект удалили во время анимации

            t += Time.fixedDeltaTime;
            Vector3 pos = Vector3.Lerp(start, target, Mathf.Clamp01(t / duration));

            if (rb != null)
            {
                if (!rb.isKinematic)
                    rb.linearVelocity = Vector3.zero;   // чтобы гравитация не копила скорость
                rb.MovePosition(pos);
            }
            else
            {
                transform.position = pos;
            }

            yield return new WaitForFixedUpdate();
        }

        transform.position = target;
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();
    }
    private IEnumerator ScaleRoutine(Vector3 target)
    {
        // Стартовый масштаб берём в момент выполнения команды, а не при вызове
        Vector3 start = transform.localScale;
        float duration = scaleSpeed > 0f ? Vector3.Distance(start, target) / scaleSpeed : 0f;
        float t = 0f;

        while (t < duration)
        {
            if (this == null) yield break;   // объект удалили во время анимации

            t += Time.fixedDeltaTime;
            transform.localScale = Vector3.Lerp(start, target, Mathf.Clamp01(t / duration));
            yield return new WaitForFixedUpdate();
        }

        transform.localScale = target;
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();
    }
    private IEnumerator RotateRoutine(float angle)
    {
        return RotateRoutine(angle, Vector3.up);
    }

    private IEnumerator RotateRoutine(float angle, Vector3 axis)
    {
        PlayMoveSound();
        Quaternion start = transform.rotation;
        Quaternion target = start * Quaternion.AngleAxis(angle, axis);

        float duration = rotateSpeed > 0f ? Mathf.Abs(angle) / rotateSpeed : 0f;
        float t = 0f;

        while (t < duration)
        {
            if (this == null) yield break;

            t += Time.fixedDeltaTime;
            transform.rotation = Quaternion.Slerp(start, target, Mathf.Clamp01(t / duration));
            yield return new WaitForFixedUpdate();
        }

        transform.rotation = target;
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();
    }
}
