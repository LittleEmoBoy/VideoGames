using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreUI : MonoBehaviour
{
    [SerializeField] private string prefix = "SCORE: ";

    private TextMeshProUGUI scoreText;

    private void Awake()
    {
        scoreText = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (LevelManager.Instance != null)
        {
            UpdateScoreText(LevelManager.Instance.CurrentScore);
            LevelManager.Instance.OnScoreChanged += UpdateScoreText;
        }
    }

    private void OnDestroy()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnScoreChanged -= UpdateScoreText;
        }
    }

    private void UpdateScoreText(int newScore)
    {
        scoreText.text = prefix + newScore;
    }
}