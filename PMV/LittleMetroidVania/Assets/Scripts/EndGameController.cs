using UnityEngine;
using TMPro;

public class EndGameController : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTxt;

    private void Start()
    {
        if (GameDataControl.Instance == null)
        {
            mensajeFinalTxt.text = "Final Result:\nGAME OVER";
            return;
        }

        bool hasWon = GameDataControl.Instance.HasWon;
        string finalMessage = hasWon
            ? "Final Result:\n\nYOU WIN!\nSCORE: " + GameDataControl.Instance.Score
            : "Final Result:\n\nYOU LOST";

        mensajeFinalTxt.text = finalMessage;
    }
}