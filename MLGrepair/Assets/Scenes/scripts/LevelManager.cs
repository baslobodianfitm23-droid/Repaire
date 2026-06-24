using UnityEngine;
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public GameOverUI gameOverUI;
    private int livesRemaining = 3; 
    private bool gameEnded = false;
    void Awake() 
    { 
        Instance = this; 
    }
    void Start()
    {
        Time.timeScale = 1f;
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.ResetCoinsForLevel();
        }
    }
    public void OnEnemyReachedBase()
    {
        if (gameEnded) return;
        livesRemaining--;
        Debug.Log("Enemy reached base! Lives remaining: " + livesRemaining);
        if (livesRemaining <= 0)
        {
            OnDefeat();
        }
    }
    public void OnVictory()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Victory!");
        if (gameOverUI != null) gameOverUI.ShowVictory();
    }
    public void OnDefeat()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Defeat!");
        if (gameOverUI != null) gameOverUI.ShowDefeat();
    }
    void OnDestroy() 
    { 
        if (Instance == this) Instance = null; 
    }
}