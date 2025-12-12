using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Customer Data")]
public class CustomerData : ScriptableObject
{
    public string customerName;

    public Sprite portrait;
    public Sprite wait;
    public Sprite success;
    public Sprite fail;

    //public List<Order> orders;

    //[TextArea] public string[] introDialog;
    //[TextArea] public string[] betweenOrdersDialog;
    //[TextArea] public string[] outroDialog;

    //[TextArea] public string[] successDialog;
    //[TextArea] public string[] failDialog;

    [Header("Greeting (เมื่อเข้าร้าน)")]
    [TextArea] public string[] greetingLines;

    [Header("Goodbye when drink is correct")]
    [TextArea] public string[] farewellSuccessLines;

    [Header("Goodbye when drink is wrong")]
    [TextArea] public string[] farewellFailLines;

    public string GetRandomFarewell(bool success)
    {
        return success ? GetRandomLine(farewellSuccessLines)
                       : GetRandomLine(farewellFailLines);
    }

    private string GetRandomLine(string[] lines)
    {
        if (lines == null || lines.Length == 0) return "";
        int index = Random.Range(0, lines.Length);
        return lines[index];
    }
}
