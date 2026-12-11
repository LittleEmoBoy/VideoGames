using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseOverlay;
    [SerializeField] private string[] allowedPauseScenes = { "Level1", "Level2" };

    public static bool IsPaused { get; private set; }

    private void Start()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (pauseOverlay != null)
        {
            pauseOverlay.SetActive(false);
        }
    }

    private void Update()
    {
        if (!CanPauseInCurrentScene()) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    private void OnDestroy()
    {
        IsPaused = false;
        Time.timeScale = 1f;
    }

    private bool CanPauseInCurrentScene()
    {
        string activeScene = SceneManager.GetActiveScene().name;

        foreach (string sceneName in allowedPauseScenes)
        {
            if (string.Equals(activeScene, sceneName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private void TogglePause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;

        if (pauseOverlay != null)
        {
            pauseOverlay.SetActive(IsPaused);
        }

        if (AudioManager.Instance == null) return;

        if (IsPaused)
        {
            AudioManager.Instance.PauseMusic();
            AudioManager.Instance.PlayPause();
        }
        else
        {
            AudioManager.Instance.PlayUnpause();
            AudioManager.Instance.ResumeMusic();
        }
    }
}