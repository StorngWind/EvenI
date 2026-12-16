using UnityEngine;
using System;

public static class StageSaveManager
{
    // PlayerPrefs에 데이터를 저장할 때 사용할 고유 키 값
    private const string SaveKey = "topDownExtended.StageInstance.v1";

    public static void SaveStageInstance(StageInstance instance)
    {
        // 인스턴스가 없거나, 실제 스테이지 데이터와 매칭(Resolve)되지 않는 잘못된 상태면 예외 발생
        if (instance == null || !instance.Resolve())
            throw new ArgumentException("Invalid stage progress.");

        // 객체를 JSON 문자열로 직렬화하여 PlayerPrefs에 기록 후 즉시 디스크에 반영
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(instance));
        PlayerPrefs.Save();
    }

    public static StageInstance LoadStageInstance()
    {
        // 저장된 키가 없으면 null 반환
        if (!PlayerPrefs.HasKey(SaveKey)) return null;

        try
        {
            string json = PlayerPrefs.GetString(SaveKey);

            // 필수 필드(stageKey, currentWave)가 JSON 문자열에 포함되어 있는지 1차 검증
            if (!json.Contains("\"stageKey\"") || !json.Contains("\"currentWave\""))
                throw new Exception("Missing progress field.");

            // JSON 문자열을 StageInstance 객체로 역직렬화
            StageInstance result = JsonUtility.FromJson<StageInstance>(json);

            // 객체 생성에 성공하고, 불러온 stageKey/currentWave가 유효한 범위인지 확인(Resolve) 후 반환
            if (result != null && result.Resolve()) return result;
        }
        catch (ArgumentException) { } // JSON 파싱 오류(FromJson) 발생 시 예외 처리

        // 데이터가 손상되었거나 유효하지 않은 스테이지 정보일 경우 경고 출력 후 기존 데이터 삭제
        Debug.LogWarning("Invalid saved progress. Starting stage 1.");
        ClearSavedStage();
        return null;
    }

    public static void ClearSavedStage()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}