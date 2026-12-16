using UnityEngine;
using System;

[Serializable]
public class StageInstance
{
    // 현재 진행 중인 스테이지의 고유 식별 번호 (기본값: 1)
    public int stageKey = 1;

    // 현재 스테이지 내에서 진행 중인 웨이브 인덱스 (0부터 시작)
    public int currentWave;

    // 현재 스테이지의 상세 정보 (런타임에 stageKey로 조회하여 캐싱하므로 직렬화/저장 대상에서 제외)
    [NonSerialized] public StageInfo currentStageInfo;

    public bool Resolve()
    {
        // stageKey에 해당하는 스테이지 정적 데이터를 검색하여 할당
        currentStageInfo = StageData.Find(stageKey);

        // 스테이지 데이터가 유효하고, 현재 웨이브가 배열 범위(0 ~ Length-1) 내에 있는지 확인
        return currentStageInfo != null && currentWave >= 0 && currentWave < currentStageInfo.waves.Length;
    }

    public bool MoveNext()
    {
        // 다음 웨이브로 인덱스 증가
        currentWave++;

        // 현재 스테이지의 모든 웨이브를 완료했다면 다음 스테이지의 첫 번째(0번) 웨이브로 초기화
        if (currentWave >= currentStageInfo.waves.Length)
        {
            stageKey++;
            currentWave = 0;
        }

        // 갱신된 stageKey와 currentWave를 기준으로 새로운 스테이지 정보를 로드 및 유효성 검증
        return Resolve();
    }
}