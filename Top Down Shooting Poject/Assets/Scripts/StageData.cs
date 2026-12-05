using System;


/// 개별 스테이지의 전체 정보를 담는 데이터 클래스

[Serializable]
public class StageInfo
{
    public int stageKey;       // 스테이지 고유 식별 번호
    public WaveData[] waves;   // 해당 스테이지에 포함된 웨이브 목록

    public StageInfo(int stageKey, WaveData[] waves)
    {
        this.stageKey = stageKey;
        this.waves = waves;
    }
}


/// 한 웨이브당 등장할 몬스터와 보스 정보를 담는 데이터 클래스

[Serializable]
public class WaveData
{
    public MonsterSpawnData[] monsters; // 웨이브에 등장하는 일반 몬스터 그룹 배열
    public bool hasBoss;                // 보스 몬스터 등장 여부
    public string bossType;             // 등장할 보스의 종류 (없을 경우 null)

    public WaveData(MonsterSpawnData[] monsters, bool boss, string bossType = null)
    {
        this.monsters = monsters;
        hasBoss = boss;
        this.bossType = bossType;
    }
}


/// 특정 몬스터의 종류와 스폰 수량을 정의하는 최소 단위 데이터 클래스

[Serializable]
public class MonsterSpawnData
{
    public string monsterType; // 몬스터 식별 이름 (예: "Goblin")
    public int spawnCount;     // 생성할 몬스터 수량

    public MonsterSpawnData(string type, int count)
    {
        monsterType = type;
        spawnCount = count;
    }
}


/// 게임 내 모든 스테이지 데이터를 메모리에 상주시켜 관리하는 정적 데이터베이스 클래스

public static class StageData
{
    // 전체 스테이지 데이터를 미리 생성해 보관하는 읽기 전용 배열
    public static readonly StageInfo[] Stages =
    {
        // 1번 스테이지 정의 (총 3개 웨이브)
        new StageInfo(1, new[]
        {
            new WaveData(new[] { new MonsterSpawnData("Goblin", 1) }, true, "OrcShaman"),
            new WaveData(new[] { new MonsterSpawnData("Goblin", 2) }, false),
            new WaveData(new[] { new MonsterSpawnData("Goblin", 30) }, true, "OrcShaman")
        }),
        // 2번 스테이지 정의 (총 3개 웨이브)
        new StageInfo(2, new[]
        {
            new WaveData(new[] { new MonsterSpawnData("Goblin", 1) }, false),
            new WaveData(new[] { new MonsterSpawnData("Goblin", 2) }, false),
            new WaveData(new[] { new MonsterSpawnData("Goblin", 30) }, true, "OrcShaman")
        })
    };

    
    /// 스테이지 키(번호)로 해당하는 StageInfo 객체를 검색해 반환
   
    public static StageInfo Find(int key)
    {
        foreach (StageInfo stage in Stages)
            if (stage.stageKey == key) return stage;

        return null; // 일치하는 스테이지가 없을 경우 null 반환
    }
}