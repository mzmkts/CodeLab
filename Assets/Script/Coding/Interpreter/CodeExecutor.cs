using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

public class CodeExecutor : MonoBehaviour
{
    public TMP_InputField codeInput;
    public TMP_Text outputText;
    public CodeParser codeParser;
    public ObjectDatabase objectDatabase;
    public SpawnerManager spawner;

    private bool isRunning;

    /// <summary>Идёт ли сейчас программа игрока (для ловушек и т.п.).</summary>
    public static bool IsRunning { get; private set; }

    public async void RunCode()
    {
        if (isRunning)
        {
            outputText.text = "Program is already running!";
            return;
        }

        CommandProcessor processor = CommandProcessor.Instance;

        if (processor == null)
        {
            outputText.text = "CommandProcessor not found!";
            return;
        }

        string code = codeInput.text;

        var tree = CSharpSyntaxTree.ParseText(code);

        var errors = tree.GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error);

        if (errors.Any())
        {
            outputText.text = string.Join("\n", errors);
            return;
        }

        // Головоломка, в комнате которой стоит игрок (null = свободная песочница)
        PuzzleZone zone = PuzzleZone.Current;

        if (zone != null && zone.IsSolved)
        {
            outputText.text = "Puzzle already solved";
            return;
        }

        isRunning = true;
        IsRunning = true;
        AudioManager.Play("run");

        try
        {
            // Каждая попытка начинается с исходного состояния комнаты
            if (zone != null)
                zone.ResetState();

            outputText.text = "Executing commands...";

            CancellationToken token = processor.BeginRun();

            var environment = new CodeEnvironment(
                objectDatabase,
                spawner
            );

            var options = ScriptOptions.Default
                .AddReferences(typeof(ObjectController).Assembly)
                .AddReferences(typeof(Vector3).Assembly)
                .AddImports("UnityEngine");

            // null = программа отработала без ошибок и (если это головоломка) решила её
            string failure = null;

            try
            {
                // Код игрока идёт в фоновом потоке: каждая команда API блокирует его,
                // пока главный поток не выполнит её до конца.
                await Task.Run(
                    () => CSharpScript.EvaluateAsync<object>(
                        code,
                        options,
                        environment,
                        typeof(CodeEnvironment),
                        token
                    ),
                    token
                );

                if (zone != null)
                {
                    // Даём объектам успокоиться и только потом проверяем результат
                    await Task.Delay(zone.settleMilliseconds);
                    failure = zone.Evaluate();
                }
            }
            catch (OperationCanceledException)
            {
                // Остановка может быть от ловушки: тогда показываем её причину
                failure = (zone != null && zone.HazardFailure != null) ? zone.HazardFailure : "Program stopped";
            }
            catch (Exception e)
            {
                failure = e.Message;
            }

            if (zone == null)
            {
                outputText.text = failure ?? "Code Executed";
            }
            else if (failure == null)
            {
                outputText.text = "Puzzle solved!";
                zone.Solve();
            }
            else
            {
                outputText.text = failure;
                zone.NotifyFailed();

                // Пауза, чтобы игрок увидел, что пошло не так, затем всё возвращается на места
                int pause = zone.HazardFailure != null ? Math.Min(zone.resetDelayMilliseconds, 700) : zone.resetDelayMilliseconds;
                await Task.Delay(pause);
                zone.ResetState();
            }
        }
        finally
        {
            isRunning = false;
            IsRunning = false;
        }
    }

    /// <summary>Для кнопки «Стоп».</summary>
    public void StopCode()
    {
        if (isRunning && CommandProcessor.Instance != null)
            CommandProcessor.Instance.CancelRun();
    }

    public void SpawnChange(SpawnerManager activeSpawner)
    {
        spawner = activeSpawner;
    }
}
