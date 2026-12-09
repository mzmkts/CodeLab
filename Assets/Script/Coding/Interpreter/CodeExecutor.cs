
using TMPro;
using UnityEngine;
using System.Linq;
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
    private bool queueFinished;

    public async void RunCode()
    {
        if (isRunning)
        {
            outputText.text = "Program is already running!";
            return;
        }

        if (CommandProcessor.Instance == null)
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

        isRunning = true;
        queueFinished = false;

        var processor = CommandProcessor.Instance;

        processor.OnQueueFinished += HandleQueueFinished;

        var environment = new CodeEnvironment(
            objectDatabase,
            spawner
        );

        var options = ScriptOptions.Default
            .AddReferences(typeof(ObjectController).Assembly)
            .AddReferences(typeof(Vector3).Assembly)
            .AddImports("UnityEngine");

        try
        {
            await CSharpScript.EvaluateAsync<object>(
                code,
                options,
                environment,
                typeof(CodeEnvironment)
            );

            if (queueFinished || !processor.IsBusy)
            {
                outputText.text = "Code Executed";
                FinishExecution();
            }
            else
            {
                outputText.text = "Executing commands...";
            }
        }
        catch (System.Exception e)
        {
            outputText.text = e.Message;
            FinishExecution();
        }
    }

    private void HandleQueueFinished()
    {
        queueFinished = true;

        if (isRunning)
        {
            outputText.text = "Code Executed";
            FinishExecution();
        }
    }

    private void FinishExecution()
    {
        isRunning = false;

        if (CommandProcessor.Instance != null)
            CommandProcessor.Instance.OnQueueFinished -= HandleQueueFinished;
    }

    public void SpawnChange(SpawnerManager activeSpawner)
    {
        spawner = activeSpawner;
    }
}
