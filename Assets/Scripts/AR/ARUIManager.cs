using UnityEngine;

/// <summary>
/// Manager UI untuk scene AR (ImageTracker).
/// Hubungkan method ke OnClick button di Inspector.
/// </summary>
public class ARUIManager : MonoBehaviour
{
    [Header("References")]
    public SceneSwitcher sceneSwitcher;

    /// <summary>
    /// Kembali ke Main Menu. Hubungkan ke OnClick button "Kembali".
    /// </summary>
    public void GoToMainMenu()
    {
        if (sceneSwitcher != null)
            sceneSwitcher.GoToMainMenu();
    }

    /// <summary>
    /// Pindah langsung ke scene VR. Hubungkan ke OnClick button "Go to VR".
    /// </summary>
    public void GoToVR()
    {
        if (sceneSwitcher != null)
            sceneSwitcher.GoToVR();
    }
}
