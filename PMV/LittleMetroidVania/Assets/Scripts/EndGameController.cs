using UnityEngine;
using TMPro;

public class EndGameController : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTxt;

    [Header("Buttons")]
    [SerializeField] private GameObject nextButton;
    [SerializeField] private RectTransform menuButtonRect;

    private void Start()
    {
        if (GameDataControl.Instance == null)
        {
            mensajeFinalTxt.text = "Final Result:\nGAME OVER";
            UpdateButtons(false);
            return;
        }

        bool hasWon = GameDataControl.Instance.HasWon;
        bool hasNextLevel = !string.IsNullOrEmpty(GameDataControl.Instance.NextLevelScene);

        string finalMessage = hasWon
            ? "Final Result:\n\nYOU WIN!\nSCORE: " + GameDataControl.Instance.Score
            : "Final Result:\n\nYOU LOST";

        mensajeFinalTxt.text = finalMessage;
        UpdateButtons(hasWon && hasNextLevel);
    }

    private void UpdateButtons(bool showNextButton)
    {
        if (nextButton != null)
        {
            nextButton.SetActive(showNextButton);
        }

        if (!showNextButton && menuButtonRect != null)
        {
            Vector2 pos = menuButtonRect.anchoredPosition;
            pos.x = 0f;
            menuButtonRect.anchoredPosition = pos;
        }
    }
}