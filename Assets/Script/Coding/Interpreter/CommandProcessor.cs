using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Threading;
using UnityEngine;

/// <summary>
/// Мост между потоком с кодом игрока и главным потоком Unity.
///
/// Код игрока выполняется в фоновом потоке. Каждый вызов API кладёт команду в очередь
/// и БЛОКИРУЕТ этот поток, пока главный поток не выполнит команду до конца
/// (корутина, физика, анимация). Поэтому следующая строка кода игрока начинается
/// только после того, как предыдущая полностью завершилась.
///
/// Команда — это корутина (IEnumerator): всё, что нужно подождать (кадр, физику,
/// анимацию), пишется обычным yield return внутри неё.
/// </summary>
public class CommandProcessor : MonoBehaviour
{
    public static CommandProcessor Instance { get; private set; }

    private class Command
    {
        public readonly Func<IEnumerator> routine;
        public Exception error;
        private readonly ManualResetEventSlim done = new ManualResetEventSlim(false);

        public Command(Func<IEnumerator> routine)
        {
            this.routine = routine;
        }

        public void Complete()
        {
            done.Set();
        }

        public void Fail(Exception e)
        {
            error = e;
            done.Set();
        }

        public void Wait(CancellationToken token)
        {
            done.Wait(token);
        }
    }

    private readonly ConcurrentQueue<Command> queue = new ConcurrentQueue<Command>();
    private CancellationTokenSource cts = new CancellationTokenSource();
    private int mainThreadId;
    private bool executing;

    /// <summary>Токен текущего запуска кода. Отменяется кнопкой «Стоп» или при выходе из игры.</summary>
    public CancellationToken Token
    {
        get { return cts.Token; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        mainThreadId = Thread.CurrentThread.ManagedThreadId;
    }

    private void OnDestroy()
    {
        CancelRun();

        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        // Команды выполняются строго по одной: пока одна не закончилась, следующую не берём.
        if (executing)
            return;

        Command command;

        if (!queue.TryDequeue(out command))
            return;

        executing = true;
        StartCoroutine(Execute(command));
    }

    private IEnumerator Execute(Command command)
    {
        IEnumerator routine = null;
        Exception error = null;

        try
        {
            routine = command.routine();
        }
        catch (Exception e)
        {
            error = e;
        }

        // Шагаем по корутине вручную: yield нельзя ставить внутрь try/catch,
        // а ошибку команды нужно передать обратно в поток игрока.
        while (error == null && routine != null)
        {
            bool hasNext = false;

            try
            {
                hasNext = routine.MoveNext();
            }
            catch (Exception e)
            {
                error = e;
            }

            if (error != null || !hasNext)
                break;

            // Остановка (например, ловушка): прерываем текущую команду сразу, не дожидаясь её конца
            if (cts.IsCancellationRequested)
            {
                error = new OperationCanceledException();
                break;
            }

            yield return routine.Current;
        }

        // Головоломка: после каждой команды объекты должны оставаться в пределах комнаты
        if (error == null)
        {
            try
            {
                PuzzleZone zone = PuzzleZone.Current;

                if (zone != null)
                    zone.CheckBounds();
            }
            catch (Exception e)
            {
                error = e;
            }
        }

        executing = false;

        if (error != null)
            command.Fail(error);
        else
            command.Complete();
    }

    /// <summary>Вызывать из главного потока перед стартом кода игрока.</summary>
    public CancellationToken BeginRun()
    {
        cts = new CancellationTokenSource();
        return cts.Token;
    }

    /// <summary>Прервать код игрока: поток проснётся с OperationCanceledException.</summary>
    public void CancelRun()
    {
        cts.Cancel();

        Command command;

        while (queue.TryDequeue(out command))
            command.Fail(new OperationCanceledException());
    }

    // ------------------------------------------------------------------
    // API для потока с кодом игрока. Все методы блокируют вызывающий поток
    // до завершения команды и пробрасывают её ошибку обратно в код игрока.
    // ------------------------------------------------------------------

    /// <summary>Выполнить корутину в главном потоке и дождаться её конца.</summary>
    public void Run(Func<IEnumerator> routine)
    {
        if (routine == null)
            return;

        if (Thread.CurrentThread.ManagedThreadId == mainThreadId)
            throw new InvalidOperationException(
                "API commands must be called from player code, not from the Unity main thread!");

        CancellationToken token = Token;
        token.ThrowIfCancellationRequested();

        Command command = new Command(routine);
        queue.Enqueue(command);

        command.Wait(token);

        if (command.error != null)
            ExceptionDispatchInfo.Capture(command.error).Throw();
    }

    /// <summary>Выполнить мгновенное действие в главном потоке.</summary>
    public void RunNow(Action action)
    {
        if (action == null)
            return;

        Run(() => Immediate(action));
    }

    /// <summary>Выполнить функцию в главном потоке и вернуть результат (для поиска объектов и т.п.).</summary>
    public T Get<T>(Func<T> func)
    {
        T result = default(T);

        RunNow(() => { result = func(); });

        return result;
    }

    private static IEnumerator Immediate(Action action)
    {
        action();
        yield break;
    }
}
