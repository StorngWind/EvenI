using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private UIManager uiManager;
    private ResourceController resource;
    private int currentWaveIndex;
    public bool IsPlaying { get; private set; }
    public PlayerController Player => playerController;
    private void Awake()
    {
        instance = this;
        Time.timeScale = 1;
        enemyManager.Init(this);
        resource = Player.GetComponent<ResourceController>();
        resource.AddHealthChangeEvent(uiManager.ChangePlayerHP);
    }
    public void StartGame()
    {
        if (IsPlaying) return;
        IsPlaying = true;
        uiManager.SetPlayGame();
        StartNextWave();
    }
    private void StartNextWave()
    {
        currentWaveIndex++;
        uiManager.ChangeWave(currentWaveIndex);
        enemyManager.StartWave(1 + currentWaveIndex / 5);
    }
    public void EndOfWave()
    {
        if (IsPlaying) StartNextWave();
    }
    public void GameOver()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        enemyManager.StopWave();
        uiManager.SetGameOver();
        Time.timeScale = 0;
    }
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnDestroy()
    {
        if (resource != null) resource.RemoveHealthChangeEvent(uiManager.ChangePlayerHP);
        if (instance == this) instance = null;
        Time.timeScale = 1;
    }
}