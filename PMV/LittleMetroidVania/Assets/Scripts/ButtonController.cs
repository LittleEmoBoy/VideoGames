using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    public void OnPlayButton()
    {
        PlayClick();

        if (GameDataControl.Instance != null)
        {
            GameDataControl.Instance.ResetData();
        }

        SceneManager.LoadScene("Level1");
    }

    public void OnNextButton()
    {
        PlayClick();

        if (GameDataControl.Instance != null &&
            !string.IsNullOrEmpty(GameDataControl.Instance.NextLevelScene))
        {
            SceneManager.LoadScene(GameDataControl.Instance.NextLevelScene);
        }
    }

    public void OnMenuButton()
    {
        PlayClick();
        SceneManager.LoadScene("Menu");
    }

    public void OnCreditsButton()
    {
        PlayClick();
        SceneManager.LoadScene("Credits");
    }

    public void OnExitButton()
    {
        PlayClick();
        Application.Quit();
    }

    private void PlayClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuButton();
        }
    }
}