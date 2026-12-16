using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Item/Stat item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public List<StatEntry> StatModifiers = new();
    public bool isTemporary;
    [Min(0)] public float duration;
}
