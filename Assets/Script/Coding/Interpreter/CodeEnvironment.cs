using System;
using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>
/// Глобальные команды, доступные коду игрока. Код выполняется в фоновом потоке,
/// поэтому вся работа с Unity идёт через CommandProcessor в главном потоке,
/// а следующая строка игрока ждёт завершения предыдущей.
/// </summary>
public class CodeEnvironment
{
    private readonly ObjectDatabase database;
    private readonly SpawnerManager spawner;

    public CodeEnvironment(ObjectDatabase database, SpawnerManager spawner)
    {
        this.database = database;
        this.spawner = spawner;
    }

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

    // Головоломка "Имя"
    public string playerName
    {
        get => Processor.Get(() => Part<NameRegistry>().PlayerName);
        set => Processor.Run(() => PlugRoutine(() => Part<NameRegistry>().PlayerName = value));
    }

    // Головоломка "Метки"
    public string labelA
    {
        get => Processor.Get(() => Part<LabelBoard>().Get(0));
        set => Processor.Run(() => PlugRoutine(() => Part<LabelBoard>().Set(0, value)));
    }

    public string labelB
    {
        get => Processor.Get(() => Part<LabelBoard>().Get(1));
        set => Processor.Run(() => PlugRoutine(() => Part<LabelBoard>().Set(1, value)));
    }

    public string labelC
    {
        get => Processor.Get(() => Part<LabelBoard>().Get(2));
        set => Processor.Run(() => PlugRoutine(() => Part<LabelBoard>().Set(2, value)));
    }

    private static T Part<T>() where T : Component
    {
        PuzzleZone zone = PuzzleZone.Current;
        T part = zone != null ? zone.GetComponent<T>() : null;

        if (part == null)
            throw new Exception("There is nothing like that here.");

        return part;
    }

    // Головоломка "Обмен": две переменные с кабелями
    public Cable cableA
    {
        get => Processor.Get(() => Cables().A);
        set => Processor.Run(() => PlugRoutine(() => Cables().A = value));
    }

    public Cable cableB
    {
        get => Processor.Get(() => Cables().B);
        set => Processor.Run(() => PlugRoutine(() => Cables().B = value));
    }

    private static CableSwap Cables()
    {
        PuzzleZone zone = PuzzleZone.Current;
        CableSwap cables = zone != null ? zone.GetComponent<CableSwap>() : null;

        if (cables == null)
            throw new Exception("There are no cables here.");

        return cables;
    }

    private IEnumerator PlugRoutine(Action plug)
    {
        plug();
        yield return new WaitForSeconds(0.6f);
    }

    public void CreateObject(string objectName, int count)
    {
        Processor.Run(() => CreateRoutine(objectName, count));
    }

    private IEnumerator CreateRoutine(string objectName, int count)
    {
        ObjectEntry entry = database.objects.Find(
            x => x.objectName == objectName
        );

        if (entry == null)
            throw new Exception("Object not found: " + objectName);

        if (count <= 0)
            throw new Exception("Count must be greater than zero!");

        if (count > entry.maxSpawn)
            throw new Exception("Spawn limit exceeded: " + entry.maxSpawn);

        // Создаём там, где стоит игрок: спавнер его комнаты
        PuzzleZone zone = PuzzleZone.Current;
        ObjectSpawner targetSpawner = zone != null && zone.spawner != null
            ? zone.spawner
            : (spawner != null ? spawner.activeSpawner : null);

        if (targetSpawner == null)
            throw new Exception("Active spawner not found!");

        // Убираем старые объекты с этим именем, но только созданные этим спавнером:
        // объекты других комнат не трогаем
        targetSpawner.spawned.RemoveAll(o =>
        {
            if (o == null)
                return true;

            if (!o.name.StartsWith(objectName + " "))
                return false;

            GameObject.Destroy(o);
            return true;
        });

        // Destroy срабатывает в конце кадра: ждём, чтобы старые объекты точно исчезли
        yield return null;
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();

        for (int i = 1; i <= count; i++)
        {
            targetSpawner.Spawn(
                entry.prefab,
                objectName + " " + i,
                i
            );

            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
        }
    }

    public void DeleteObject(string objectName)
    {
        Processor.Run(() => DeleteRoutine(objectName));
    }

    private IEnumerator DeleteRoutine(string objectName)
    {
        PuzzleZone puzzle = PuzzleZone.Current;

        if (puzzle == null)
            throw new Exception("There is nothing to delete here.");

        GameObject obj = puzzle.FindObject(objectName);

        if (obj == null || !obj.activeInHierarchy)
            throw new Exception("Object not found: " + objectName);

        // В головоломке объекты комнаты только выключаются, чтобы сброс мог их вернуть
        PuzzleZone zone = PuzzleZone.Current;

        if (zone != null)
            zone.Remove(obj);
        else
            GameObject.Destroy(obj);

        yield return null;
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();
    }

    public ObjectController GetObject(string objectName)
    {
        return Processor.Get(() =>
        {
            // Доступны только объекты комнаты, где стоит игрок
            PuzzleZone zone = PuzzleZone.Current;

            if (zone == null)
                throw new Exception("There is nothing to control here.");

            GameObject found = zone.FindObject(objectName);

            if (found == null || !found.activeInHierarchy)
                throw new Exception("Object not found: " + objectName);

            ObjectController controller = found.GetComponent<ObjectController>();

            if (controller == null)
                throw new Exception("Object cannot be controlled: " + objectName);

            return controller;
        });
    }
}
