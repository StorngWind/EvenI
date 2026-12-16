using UnityEngine;
using System.Collections.Generic;


public class StatHandler : MonoBehaviour
{
    [SerializeField] private StatData statData;
    private readonly Dictionary<StatType, float> currentStats = new();
    private bool initialized;

    public int Health => Mathf.Max(1, Mathf.RoundToInt(GetStat(StatType.Health)));
    public float Speed => Mathf.Max(0f, GetStat(StatType.Speed));

    private void Awake()
    {
        InitializeStats();
    }

    private void InitializeStats()
    {
        if (initialized) return;
        foreach(StatEntry entry in statData.stats)
            currentStats[entry.statType] = entry.baseValue;
        initialized = true;
    }

    public float GetStat(StatType type)
    {
        InitializeStats();
        return currentStats.TryGetValue(type, out float value) ? value : 0;
    }
}
