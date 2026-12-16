using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class EnemyManager : MonoBehaviour
{
    private Coroutine waveRoutine; //웨이브 코루틴

    [SerializeField] private GameObject[] itemPrefabs;
    [SerializeField] private Transform itemContainer;

    [SerializeField]
    private List<GameObject> enemyPrefabs; // 생성 할 적 프리팹 리스트

    [SerializeField]
    private List<Rect> spawnAreas; //적을 생성할 영역 리스트

    [SerializeField]
    private Color gizmoColor = new Color(1, 0, 0, 0.3f);

    private List<EnemyController> activeEnemies = new List<EnemyController>(); //현재 활성화된 적들

    private bool enemySpawnComplite;  //현재 웨이브 스폰이 완료되었는지 여부

    [SerializeField] private Transform enemyContainer;
    [SerializeField] private float timeBetweenSpawns = 0.2f; //개별 적 생성 간 간격
    [SerializeField] private float timeBetweenWaves = 1.0f;  //웨이브 간 대기 시간
    
    GameManager gameManager;

    public void Init(GameManager gameManager)
    {
        this.gameManager = gameManager;
    }

    private readonly Dictionary<string, GameObject> prefabByName = new();

    // 특정 스테이지의 지정된 웨이브를 시작하는 메서드
    public void StartStage(StageInfo stage, int waveIndex)
    {
        // 1. 기존에 실행 중이던 스폰 코루틴 및 상태 초기화
        StopWave();

        // 2. 프리팹 이름으로 빠르게 찾을 수 있도록 딕셔너리 재구성
        prefabByName.Clear();
        foreach (GameObject prefab in enemyPrefabs)
        {
            prefabByName.Add(prefab.name, prefab);
        }

        // 3. 데이터 유효성 검증 (방어 코드: 오타나 누락된 프리팹/스폰 구역 확인)
        WaveData wave = stage.waves[waveIndex];
        foreach (MonsterSpawnData group in wave.monsters)
            if (!prefabByName.ContainsKey(group.monsterType))
                throw new InvalidOperationException("Unkown enemy: " + group.monsterType);

        if (wave.hasBoss && !prefabByName.ContainsKey(wave.bossType))
            throw new InvalidOperationException("Unkown boss: " + wave.bossType);

        if (spawnAreas.Count == 0)
            throw new InvalidOperationException("No spawn areas defined");

        // 4. 검증 통과 후 비동기 웨이브 스폰 코루틴 시작
        waveRoutine = StartCoroutine(SpawnStage(wave));
    }

  
    // 진행 중인 모든 웨이브 코루틴과 스폰 상태를 즉시 중지 및 초기화
    public void StopWave()
    {
        StopAllCoroutines();
        waveRoutine = null;
        enemySpawnComplite = false;
    }

   
    // 시간 간격을 두고 일반 몬스터와 보스를 순차적으로 소환하는 코루틴
    private IEnumerator SpawnStage(WaveData wave)
    {
        enemySpawnComplite = false;

        // 웨이브 시작 전 대기 시간
        yield return new WaitForSeconds(timeBetweenWaves);

        // 웨이브에 정의된 일반 몬스터 그룹 순회
        foreach (MonsterSpawnData group in wave.monsters)
        {
            // 몬스터 그룹 간 스폰 대기 시간
            yield return new WaitForSeconds(timeBetweenSpawns);

            // 지정된 수량(spawnCount)만큼 반복 소환
            for (int i = 0; i < group.spawnCount; i++)
                SpawnEnemy(group.monsterType);
        }

        // 보스 웨이브인 경우 추가 대기 후 보스 소환
        if (wave.hasBoss)
        {
            yield return new WaitForSeconds(timeBetweenSpawns);
            SpawnEnemy(wave.bossType);
        }

        // 모든 몬스터 스폰 완료 처리
        enemySpawnComplite = true;
        waveRoutine = null;

        // 스폰이 끝나는 시점에 이미 필드의 적이 모두 처치되었다면 즉시 웨이브 종료 호출
        if (activeEnemies.Count == 0)
            gameManager.EndOfWave();
    }

    
    // 등록된 스폰 영역 중 무작위 위치에 적 프리팹을 생성하고 초기화하는 메서드
    private void SpawnEnemy(string prefabName)
    {
        // 1. 스폰 구역 리스트 중 하나를 랜덤 선택하고, 해당 사각형(Rect) 내부의 임의 좌표 계산
        Rect area = spawnAreas[Random.Range(0, spawnAreas.Count)];
        Vector2 position = new(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax));

        // 2. 적 오브젝트 인스턴스화 (enemyContainer 하위로 정리)
        GameObject spawned = Instantiate(prefabByName[prefabName], position, Quaternion.identity, enemyContainer);

        // 3. 적 컨트롤러 초기화 (매니저 참조 및 추적 대상 플레이어 전달) 후 활성 리스트에 등록
        EnemyController enemy = spawned.GetComponent<EnemyController>();
        enemy.Init(this, gameManager.Player.transform);
        activeEnemies.Add(enemy);
    }

    //기즈모를 그려 영역을 시각화
    private void OnDeawFizmosSeleted()
    {
        if (spawnAreas == null) return;

        Gizmos.color = gizmoColor;
        foreach(var area in spawnAreas)
        {
            Vector3 center = new Vector3(area.x + area.width / 2, area.y + area.height / 2);
            Vector3 size = new Vector3(area.width, area.height);
            Gizmos.DrawCube(center, size);
        }
    }

    public void RemoveEnemyOnDeath(EnemyController enemy)
    {

        if(!activeEnemies.Remove(enemy)) return;
        if (gameManager.IsPlaying && itemPrefabs.Length > 0)
        {
            GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            Instantiate(prefab, enemy.transform.position, Quaternion.identity, itemContainer);
        }
        if(enemySpawnComplite && activeEnemies.Count ==0)
                gameManager.EndOfWave();
    }

}
