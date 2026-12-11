using UnityEngine;

public class GameDataControl : MonoBehaviour
{
    public static GameDataControl Instance { get; private set; }

    public int Score { get; set; }
    public bool HasWon { get; set; }
    public string NextLevelScene { get; set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetData()
    {
        Score = 0;
        HasWon = false;
        NextLevelScene = string.Empty;
    }
}