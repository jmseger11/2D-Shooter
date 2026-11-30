using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadIntro()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("intro");
    }

    public void LoadPreferences()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("preferences");
    }

    public void LoadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("game");
    }

    public void LoadExit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("exit");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}