using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public event Action OnAllEnemiesDefeated;
    public event Action<int> OnScoreChanged;

    [Header("Score Settings")]
    [SerializeField] private int startingScore = 1000;
    [SerializeField] private float scoreDecayPerSecond = 10f;
    [SerializeField] private int bonusPerRemainingLife = 100;

    [Header("Level Settings")]
    [SerializeField] private string endSceneName = "EndLevel";
     [SerializeField] private string nextLevelSceneName = "";
    [SerializeField] private bool winOnAllEnemiesDefeated = false;
    [SerializeField] private float autoWinDelay = 0.5f;

    private float currentScore;
    private int lastDisplayedScore;
    private int enemiesRemaining;
    private bool levelEnded;

    public int CurrentScore => Mathf.FloorToInt(currentScore);
    public int EnemiesRemaining => enemiesRemaining;
    public bool AllEnemiesDefeated => enemiesRemaining <= 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        currentScore = startingScore;
        lastDisplayedScore = CurrentScore;
        enemiesRemaining = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
    }

    private void Update()
    {
        if (levelEnded || currentScore <= 0f) return;

        currentScore = Mathf.Max(0f, currentScore - scoreDecayPerSecond * Time.deltaTime);
        CheckScoreChanged();
    }

    public void AddScore(int points)
    {
        if (levelEnded || points == 0) return;

        currentScore = Mathf.Max(0f, currentScore + points);
        CheckScoreChanged();
    }

    public void NotifyEnemyDefeated(int scorePoints = 0)
    {
        if (levelEnded) return;

        if (scorePoints > 0)
        {
            AddScore(scorePoints);
        }

        enemiesRemaining = Mathf.Max(0, enemiesRemaining - 1);

        if (enemiesRemaining == 0)
        {
            OnAllEnemiesDefeated?.Invoke();

            if (winOnAllEnemiesDefeated)
            {
                StartCoroutine(AutoWinRoutine());
            }
        }
    }

    private IEnumerator AutoWinRoutine()
    {
        if (autoWinDelay > 0f)
        {
            yield return new WaitForSeconds(autoWinDelay);
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        int remainingLives = player != null ? player.NumLives : 0;
        WinLevel(remainingLives);
    }

    public void WinLevel(int remainingLives)
    {
        if (levelEnded) return;
        levelEnded = true;

        int finalScore = CurrentScore + remainingLives * bonusPerRemainingLife;

        if (GameDataControl.Instance != null)
        {
            GameDataControl.Instance.Score = finalScore;
            GameDataControl.Instance.HasWon = true;
            GameDataControl.Instance.NextLevelScene = nextLevelSceneName;
        }

        SceneManager.LoadScene(endSceneName);
    }

    public void LoseLevel()
    {
        if (levelEnded) return;
        levelEnded = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }

        if (GameDataControl.Instance != null)
        {
            GameDataControl.Instance.Score = 0;
            GameDataControl.Instance.HasWon = false;
            GameDataControl.Instance.NextLevelScene = string.Empty;
        }

        SceneManager.LoadScene(endSceneName);
    }

    private void CheckScoreChanged()
    {
        int displayScore = CurrentScore;
        if (displayScore != lastDisplayedScore)
        {
            lastDisplayedScore = displayScore;
            OnScoreChanged?.Invoke(displayScore);
        }
    }
}