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

        IsPlaying = true;
        uiManager.SetPlayGame();
        StartNextWave();
    }

    // 다음 웨이브 시작 및 난이도 증가
    private void StartNextWave()
    {
        currentWaveIndex++;
        uiManager.ChangeWave(currentWaveIndex);
        enemyManager.StartWave(1 + currentWaveIndex / 5); // 5웨이브마다 적 스폰 수/강도 증가
        cameraShake.ShakeCamera(1, 0.8f, 1);              // 웨이브 시작 연출용 카메라 흔들림
    }

    // 현재 웨이브 종료 시 호출
    public void EndOfWave()
    {
        if (IsPlaying) StartNextWave();
    }

    // 게임 오버 처리
    public void GameOver()
    {
        if (!IsPlaying) return;

        IsPlaying = false;
        enemyManager.StopWave();
        uiManager.SetGameOver();
        Time.timeScale = 0; // 게임 일시정지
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