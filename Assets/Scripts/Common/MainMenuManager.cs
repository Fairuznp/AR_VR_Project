using UnityEngine;

/// <summary>
/// Manager untuk scene MainMenu.
/// Hubungkan method ke OnClick button di Inspector.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("References")]
    public SceneSwitcher sceneSwitcher;

    void Start()
    {
        // Pastikan layar tidak sleep saat di menu
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    /// <summary>
    /// Masuk ke scene AR. Hubungkan ke OnClick button "Lihat AR".
    /// </summary>
    public void GoToAR()
    {
        if (sceneSwitcher != null)
            sceneSwitcher.GoToAR();
    }

    /// <summary>
    /// Masuk ke scene VR. Hubungkan ke OnClick button "Lihat VR".
    /// </summary>
    public void GoToVR()
    {
        if (sceneSwitcher != null)
            sceneSwitcher.GoToVR();
    }
}
