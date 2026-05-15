using UnityEngine;

/// <summary>
/// Manages VR scene UI elements: buttons for switching scenes,
/// reset camera, toggle gyroscope, etc.
/// Attach ke GameObject di scene VR.
/// Hubungkan method di bawah ke OnClick masing-masing button di Inspector.
/// </summary>
public class VRUIManager : MonoBehaviour
{
    [Header("References")]
    [Tooltip("VR Camera Controller di scene")]
    public VRCameraController vrCamera;

    [Tooltip("Scene Switcher di scene")]
    public SceneSwitcher sceneSwitcher;

    private bool gyroEnabled = true;

    /// <summary>
    /// Pindah ke scene AR. Hubungkan ke OnClick button "Go to AR".
    /// </summary>
    public void GoToAR()
    {
        if (sceneSwitcher != null)
            sceneSwitcher.GoToAR();
    }

    /// <summary>
    /// Reset posisi view kamera. Hubungkan ke OnClick button "Reset View".
    /// </summary>
    public void ResetView()
    {
        if (vrCamera != null)
            vrCamera.ResetDragOffset();
    }

    /// <summary>
    /// Toggle gyroscope on/off. Hubungkan ke OnClick button "Toggle Gyro".
    /// </summary>
    public void ToggleGyro()
    {
        gyroEnabled = !gyroEnabled;
        if (vrCamera != null)
            vrCamera.ToggleGyroscope(gyroEnabled);

        Debug.Log("[VRUIManager] Gyroscope: " + (gyroEnabled ? "ON" : "OFF"));
    }

    public void GoToMainMenu()
    {
        if (sceneSwitcher != null)
            sceneSwitcher.GoToMainMenu();
    }
}
