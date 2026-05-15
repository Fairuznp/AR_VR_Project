using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Script untuk berpindah antara scene AR dan VR.
/// Bisa dipanggil dari UI Button.
/// Attach script ini ke GameObject (misal: UIManager) di kedua scene.
/// </summary>
public class SceneSwitcher : MonoBehaviour
{
    [Header("Scene Names")]
    [Tooltip("Nama scene AR (harus ada di Build Settings)")]
    public string arSceneName = "ImageTracker";

    [Tooltip("Nama scene VR (harus ada di Build Settings)")]
    public string vrSceneName = "VRScene";

    [Tooltip("Nama scene MainMenu (harus ada di Build Settings)")]
    public string mainMenuSceneName = "MainMenu";

    /// <summary>
    /// Pindah ke scene AR
    /// </summary>
    public void GoToAR()
    {
        Debug.Log("[SceneSwitcher] Berpindah ke scene AR: " + arSceneName);
        SceneManager.LoadScene(arSceneName);
    }

    /// <summary>
    /// Pindah ke scene VR
    /// </summary>
    public void GoToVR()
    {
        Debug.Log("[SceneSwitcher] Berpindah ke scene VR: " + vrSceneName);
        SceneManager.LoadScene(vrSceneName);
    }

    public void GoToMainMenu()
    {
        Debug.Log("[SceneSwitcher] Berpindah ke scene MainMenu: " + mainMenuSceneName);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    /// <summary>
    /// Reload scene saat ini
    /// </summary>
    public void ReloadCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        Debug.Log("[SceneSwitcher] Reload scene: " + currentScene);
        SceneManager.LoadScene(currentScene);
    }
}
