using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemyManager enemyManager;

    private int wave;
    public bool IsPlaying { get; private set; } = true;
    public PlayerController player => playerController;
    private void Awake()
    {
        instance = this;
        enemyManager.Init(this);
    }

    private void Start()
    {
        EndOfWave();
    }

    public void EndOfWave()
    {
        wave++;
        enemyManager.StartWave(1 + wave / 5);
    }

    public void GameOver() { IsPlaying = false; enemyManager.StopWave(); }
}
