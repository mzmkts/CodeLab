using UnityEngine;
using TMPro;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Linq;

public class CodeParser : MonoBehaviour
{
    public TMP_InputField codeInput;
    public TMP_Text outputText;

    public void CheckCode() {
        string code = codeInput.text;

        var tree = CSharpSyntaxTree.ParseText(code);
        var errors = tree.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error);

        outputText.text = "";

        foreach(var error in errors)
        {
            outputText.text += error.ToString() + "\n";
        }

        if(outputText.text == "")
        {
            outputText.text = "Syntax OK!";
        }
    }
}
