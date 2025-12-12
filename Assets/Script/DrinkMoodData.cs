using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Drink Mood Data")]
public class DrinkMoodData : ScriptableObject
{
    public DrinkMood mood;

    [Header("Lines the customer says when order")]
    [TextArea] public string[] orderLines;

    public string GetRandomOrderLine()
    {
        if (orderLines == null || orderLines.Length == 0) return "";
        int index = Random.Range(0, orderLines.Length);
        return orderLines[index];
    }
}
