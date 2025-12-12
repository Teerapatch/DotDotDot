using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "Scriptable Objects/Ingredient")]
public class Ingredient : ScriptableObject
{
    public string _name;
    public int costPerUnit;
    public Sprite icon;
}
