using UnityEngine;
using System.Collections.Generic;
using System.Collections;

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

    public void ModifyStat(StatType type, float amount, bool permanent, float duration) //스탯 타입 , 증가량, 지속시간
    {
        InitializeStats();
        if(!permanent && duration <= 0) return;
        if (!currentStats.ContainsKey(type)) currentStats[type] = 0;
        currentStats[type] += amount;
        if(!permanent) StartCoroutine(RemoveAfterDuration(type, amount, duration));
    }

    private IEnumerator RemoveAfterDuration(StatType type, float amount, float duration)
    {
        yield return new WaitForSeconds(duration);
        currentStats[type] -= amount;
    }
}
