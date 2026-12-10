using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    public void OnPlayButton()
    {
        PlayClick();
        SceneManager.LoadScene("Level2");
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