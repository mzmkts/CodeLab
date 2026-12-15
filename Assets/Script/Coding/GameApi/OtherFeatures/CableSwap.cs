using UnityEngine;

/// <summary>Кабель можно только переложить из переменной в переменную: создать новый игрок не может.</summary>
public class Cable
{
    public string Color { get; }

    internal Cable(string color)
    {
        Color = color;
    }

    public override string ToString() => Color + " cable";
}

/// <summary>
/// Головоломка "Обмен". Повесь на тот же объект, что и PuzzleZone.
/// В начале в гнезде A синий кабель, в гнезде B красный. Решено, когда они поменялись местами.
/// </summary>
public class CableSwap : MonoBehaviour
{
    public Renderer socketA;
    public Renderer socketB;

    [Header("Кубы (необязательно): сами переезжают в гнёзда")]
    public Transform blueCube;
    public Transform redCube;
    public float cubeHeight = 0.6f;
    public float moveSpeed = 6f;

    private Vector3 blueTarget, redTarget;

    private readonly Cable red = new Cable("red");
    private readonly Cable blue = new Cable("blue");

    private Cable a;
    private Cable b;

    public Cable A
    {
        get => a;
        set { a = value; Paint(socketA, a); }
    }

    public Cable B
    {
        get => b;
        set { b = value; Paint(socketB, b); }
    }

    public bool IsSwapped => a == red && b == blue;

    private void Awake() => ResetState();

    private void Update()
    {
        Move(blueCube, blueTarget);
        Move(redCube, redTarget);
    }

    private void Move(Transform cube, Vector3 target)
    {
        if (cube != null)
            cube.position = Vector3.MoveTowards(cube.position, target, moveSpeed * Time.deltaTime);
    }

    public void ResetState()
    {
        A = blue;
        B = red;

        if (blueCube != null) blueCube.position = blueTarget;
        if (redCube != null) redCube.position = redTarget;
    }

    private void Paint(Renderer socket, Cable cable)
    {
        if (socket == null)
            return;

        Vector3 spot = socket.transform.position + Vector3.up * cubeHeight;

        if (cable == blue) blueTarget = spot;
        else if (cable == red) redTarget = spot;

        socket.material.color = cable == null ? Color.gray : cable == red ? Color.red : Color.blue;
    }
}
