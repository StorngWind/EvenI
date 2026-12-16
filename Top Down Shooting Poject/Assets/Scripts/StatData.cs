using System.Collections.Generic;
using System;
using UnityEngine;

public enum StatType { Health, Speed, ProjectileCount }

    [Serializable] 
    public class StatEntry
{
    public StatType statType;
    public float baseValue;
}


[CreateAssetMenu(fileName = "NewStatData", menuName = "Stat/CharacterStats")]
public class  StatData : ScriptableObject
{
    public string characterName;
    public List<StatEntry> stats = new();
}
