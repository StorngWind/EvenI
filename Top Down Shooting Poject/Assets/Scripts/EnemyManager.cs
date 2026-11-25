using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class EnemyManager : MonoBehaviour
{
    private Coroutine waveRoutine; //웨이브 코루틴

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


    //웨이브 시작 (생성할 적 수)
    public void StartWave(int waveCount)
    {
        if(waveCount <= 0) //기존 웨이브가 진행 중이면 중단
        {
            gameManager.EndOfWave();
            return;
        }

        if(waveRoutine != null) 
            StopCoroutine(waveRoutine);
        //새로운 웨이브 시작
        waveRoutine = StartCoroutine(SpawnWave(waveCount));
    }

    //진행중인 모든 웨이브와 스폰 중지
    public void StopWave()
    {
        StopAllCoroutines();
    }

    //지정된 수 만큼 적을 생성하는 코루틴
    private IEnumerator SpawnWave (int waveCount)
    {
        enemySpawnComplite = false;
        yield return new WaitForSeconds(timeBetweenWaves);

        for (int i = 0; i < waveCount; i++)
        {
            //웨이브간 대기시간
            yield return new WaitForSeconds(timeBetweenSpawns); 
            SpawnRandomEnemy();
        }

        enemySpawnComplite = true;
        if(activeEnemies.Count == 0) gameManager.EndOfWave();
    }

    // 적 하나를 랜덤 위치에 생성
    private void SpawnRandomEnemy()
    {
        if(enemyPrefabs.Count == 0 || spawnAreas.Count == 0)
        {
            Debug.LogWarning("Enemy Prefabs 또는 Spawn Areas가 설정되지 않았습니다.");
            return;
        }

        //랜덤한 적 프리팹 선택
        GameObject randomPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
        //랜덤한 영역 선택
        Rect randomArea = spawnAreas[Random.Range(0, spawnAreas.Count)];

        Vector2 randomPosition = new Vector2(
            Random.Range(randomArea.xMin, randomArea.xMax),
            Random.Range(randomArea.yMin, randomArea.yMax));

        //적 생성 및 리스트에 추가
        GameObject spawnedEnemy = Instantiate(randomPrefab, new Vector3(randomPosition.x, randomPosition.y),
            Quaternion.identity, enemyContainer);
        EnemyController enemyController = spawnedEnemy.GetComponent<EnemyController>();
        enemyController.Init(this, gameManager.Player.transform);

        activeEnemies.Add(enemyController);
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
        activeEnemies.Remove(enemy);
        if(enemySpawnComplite && activeEnemies.Count ==0)
                gameManager.EndOfWave();
    }

}
