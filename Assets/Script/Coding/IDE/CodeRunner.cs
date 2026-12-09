
//using UnityEngine;
//using TMPro;
//using System.Collections;

//public class CodeRunner : MonoBehaviour
//{
//    public TMP_InputField codeInput;
//    public ObjectController targetObject;
//    public TMP_Text outputText;

//    public void RunCode()
//    {
//        StartCoroutine(ExecuteCode());
//    }

//    int GetValue(string command)
//    {
//        string value = command.Split('(')[1].Split(')')[0];

//        return int.Parse(
//            value,
//            System.Globalization.CultureInfo.InvariantCulture
//        );
//    }
//    IEnumerator ExecuteCode()
//    {
//        string[] lines = codeInput.text.Split('\n');

//        outputText.text = "";

//        foreach (string line in lines)
//        {
//            string command = line.Trim();

//            if (command.StartsWith("object.MoveForward("))
//            {
//                int value = GetValue(command);
//                yield return targetObject.MoveForward(value);
//            }
//            else if (command.StartsWith("object.MoveBackward("))
//            {
//                int value = GetValue(command);
//                yield return targetObject.MoveBackward(value);
//            }
//            else if (command.StartsWith("object.MoveRight("))
//            {
//                int value = GetValue(command);
//                yield return targetObject.MoveRight(value);
//            }
//            else if (command.StartsWith("object.MoveLeft("))
//            {
//                int value = GetValue(command);
//                yield return targetObject.MoveLeft(value);
//            }
//            else if (command.StartsWith("object.MoveUp("))
//            {
//                int value = GetValue(command);
//                yield return targetObject.MoveUp(value);
//            }
//            else if (command.StartsWith("object.MoveDown("))
//            {
//                int value = GetValue(command);
//                yield return targetObject.MoveDown(value);
//            }
//            else if (command.StartsWith("object.RotateRight()"))
//            {
//                yield return targetObject.RotateRight();
//            }
//            else if (command.StartsWith("object.RotateLeft()"))
//            {
//                yield return targetObject.RotateLeft();
//            }
//            else
//            {
//                outputText.text += "Unknown command: " + command + "\n";
//                yield return null;
//            }
//        }

//        outputText.text += "Program finished!";
//    }
//}
