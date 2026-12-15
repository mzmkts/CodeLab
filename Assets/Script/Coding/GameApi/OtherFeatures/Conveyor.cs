using System.Collections.Generic;
using UnityEngine;

public class Conveyor : MonoBehaviour
{
    public bool isOn = false;

    [Tooltip("Куда едет лента (в осях самой ленты: Z = вперёд по ленте)")]
    public Vector3 direction = Vector3.forward;

    public float speed = 2.5f;

    [Header("Sound")]
    [Tooltip("Откуда слышен гул ленты. Пусто = сам объект")]
    public Transform soundPoint;
    public float soundMinDistance = 3f;
    public float soundMaxDistance = 25f;

    private AudioSource hum;

    // Сколько секунд объект реально ехал по включённой ленте (для ConveyorEnd)
    private static readonly Dictionary<Rigidbody, float> rideTime = new Dictionary<Rigidbody, float>();

    public static float GetRideTime(Rigidbody body)
    {
        float t;
        return body != null && rideTime.TryGetValue(body, out t) ? t : 0f;
    }

    public static void ClearRideTimes()
    {
        rideTime.Clear();
        supported.Clear();
    }

    // Объекты, которые прямо сейчас лежат на какой-либо ленте
    private static readonly Dictionary<Rigidbody, int> contacts = new Dictionary<Rigidbody, int>();

    // Когда объект последний раз реально стоял НА ленте (опора снизу), а не упирался в её бок
    // (Stay не приходит, когда объект уснул, поэтому держим флаг до выхода из контакта)
    private static readonly HashSet<Rigidbody> supported = new HashSet<Rigidbody>();

    public static bool IsOnBelt(Rigidbody body)
    {
        return body != null && supported.Contains(body);
    }

    private void CheckSupport(Collision collision)
    {
        Rigidbody body = collision.rigidbody;

        if (body == null || body.isKinematic)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint c = collision.GetContact(i);

            // контакт снизу объекта и поверхность почти горизонтальная
            if (Mathf.Abs(c.normal.y) > 0.7f && c.point.y < body.worldCenterOfMass.y - 0.05f)
            {
                supported.Add(body);
                return;
            }
        }

        supported.Remove(body);
    }

    private void OnCollisionStay(Collision collision)
    {
        CheckSupport(collision);
    }

    private readonly HashSet<Rigidbody> touching = new HashSet<Rigidbody>();
    private readonly List<Rigidbody> remove = new List<Rigidbody>();

    private void StartHum()
    {
        if (hum == null)
        {
            GameObject host = soundPoint != null ? soundPoint.gameObject : gameObject;
            hum = host.AddComponent<AudioSource>();
            hum.clip = Resources.Load<AudioClip>("Audio/conveyor");
            hum.loop = true;
            hum.spatialBlend = 1f;
            hum.rolloffMode = AudioRolloffMode.Linear;
            hum.minDistance = soundMinDistance;
            hum.maxDistance = soundMaxDistance;
        }

        if (hum.clip == null)
            return;

        hum.volume = PlayerPrefs.GetFloat("vol_fx", 0.9f);

        if (!hum.isPlaying)
            hum.Play();
    }

    private void StopHum()
    {
        if (hum != null)
            hum.Stop();
    }

    public void TurnOn()
    {
        isOn = true;
        StartHum();
    }

    public void TurnOff()
    {
        isOn = false;
        StopHum();
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody body = collision.rigidbody;

        CheckSupport(collision);

        if (body != null && !body.isKinematic && touching.Add(body))
        {
            int n;
            contacts.TryGetValue(body, out n);
            contacts[body] = n + 1;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        Rigidbody body = collision.rigidbody;

        if (body != null)
            supported.Remove(body);

        if (body != null && touching.Remove(body))
        {
            int n;
            contacts.TryGetValue(body, out n);
            contacts[body] = Mathf.Max(0, n - 1);
        }
    }

    private void FixedUpdate()
    {
        if (touching.Count == 0)
            return;

        Vector3 step = transform.TransformDirection(direction).normalized * speed * Time.fixedDeltaTime;
        remove.Clear();

        foreach (Rigidbody body in touching)
        {
            if (body != null && body.gameObject.activeInHierarchy && !body.isKinematic && supported.Contains(body))
            {
                float t;
                rideTime.TryGetValue(body, out t);
                rideTime[body] = t + Time.fixedDeltaTime;
            }

            // Объект удалили или выключили (например, сброс головоломки)
            if (body == null || !body.gameObject.activeInHierarchy)
            {
                remove.Add(body);
                continue;
            }

            // kinematic: например, куб сейчас держат в руках
            if (!isOn || body.isKinematic)
                continue;

            body.WakeUp();

            // гасим инерцию и вращение, падение (Y) оставляем гравитации
            body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
            body.angularVelocity = Vector3.zero;

            // просто сдвигаем куб к концу ленты
            body.position += step;
        }

        foreach (Rigidbody body in remove)
            touching.Remove(body);
    }

    private void OnDisable()
    {
        StopHum();

        foreach (Rigidbody body in touching)
        {
            int n;

            if (body != null && contacts.TryGetValue(body, out n))
                contacts[body] = Mathf.Max(0, n - 1);
        }

        touching.Clear();
    }
}
