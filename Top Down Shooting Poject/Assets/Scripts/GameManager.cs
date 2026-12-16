using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // 싱글톤 인스턴스

    [Header("필수 매니저 및 컴포넌트 참조")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private CameraShake cameraShake;

    private int stageKey = 1; // 현재 진행 중인 스테이지 번호
    private StageInstance progress; // 현재 스테이지 진행 상황
    private ResourceController resource; // 플레이어 체력 관리 컴포넌트
    private int currentWaveIndex;        // 현재 웨이브 번호

    public bool IsPlaying { get; private set; } // 게임 진행 중 여부
    public PlayerController Player => playerController;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1; // 게임 속도 정상화

        // 각 매니저 초기화 및 플레이어 체력 변경 이벤트 연결
        enemyManager.Init(this);
        resource = Player.GetComponent<ResourceController>();
        resource.AddHealthChangeEvent(uiManager.ChangePlayerHP);
    }

    // 게임 시작 처리
    public void StartGame()
    {
        if (IsPlaying) return;
        progress = StageSaveManager.LoadStageInstance() ?? new StageInstance();
        progress.Resolve();

        IsPlaying = true;
        uiManager.SetPlayGame();
        StartStage();
    }

    private void StartStage()
    {
        uiManager.ChangeProgress(progress.stageKey, progress.currentWave + 1);
        WaveData wave = progress.currentStageInfo.waves[progress.currentWave];
        if (wave.hasBoss) cameraShake.ShakeCamera(1, .8f, 1);
        enemyManager.StartStage(progress.currentStageInfo, progress.currentWave);
        StageSaveManager.SaveStageInstance(progress);
    }

    // 현재 웨이브 종료 시 호출
    public void EndOfWave()
    {
        if (!IsPlaying) return;

        if (progress.MoveNext()) StartStage();
        else FinishGame(true);
    }

    // 게임 오버 처리
    public void GameOver()
    {
        FinishGame(false);
    }

    private void FinishGame(bool completed)
    {
        if (!IsPlaying) return;
        StageSaveManager.ClearSavedStage();
        IsPlaying = false;
        enemyManager.StopWave();
        uiManager.SetGameOver(completed);
        cameraShake.StopShake();
        Time.timeScale = 0;
    }

    // 현재 씬 재시작
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 오브젝트 파괴 시 이벤트 해제 및 상태 초기화 (메모리 누수 방지)
    private void OnDestroy()
    {
        if (resource != null) resource.RemoveHealthChangeEvent(uiManager.ChangePlayerHP);
        if (instance == this) instance = null;
        Time.timeScale = 1;
    }
}