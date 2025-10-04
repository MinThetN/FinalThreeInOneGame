using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // If the target scenes don’t exist yet, these will just log.
    // After you create the scenes and add them to Build Settings, these will load them.

    [Header("Scene Names (must match Build Settings)")]
    public string driverScene = "DriverScene";
    public string flyScene    = "FlyScene";
    public string sumoScene   = "SumoScene";

    public void PlayDriver()
    {
        TryLoad(driverScene);
    }

    public void PlayFly()
    {
        TryLoad(flyScene);
    }

    public void PlaySumo()
    {
        TryLoad(sumoScene);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void TryLoad(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("No scene name set.");
            return;
        }

        // If the scene isn’t in Build Settings yet, this will throw at runtime.
        // For now, this helps catch mistakes early.
        SceneManager.LoadScene(sceneName);
    }
}
