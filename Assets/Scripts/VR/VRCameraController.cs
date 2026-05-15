using UnityEngine;

/// <summary>
/// VR Camera Controller yang menggunakan gyroscope HP dan touch/drag input.
/// Gyroscope mengontrol orientasi kamera, dan sentuhan jari bisa menggeser view.
/// Attach script ini ke Main Camera di scene VR.
/// </summary>
public class VRCameraController : MonoBehaviour
{
    [Header("Gyroscope Settings")]
    [Tooltip("Aktifkan gyroscope untuk kontrol kamera")]
    public bool useGyroscope = true;

    [Header("Touch Drag Settings")]
    [Tooltip("Sensitivitas drag horizontal (derajat per pixel)")]
    public float touchSensitivityX = 0.15f;

    [Tooltip("Sensitivitas drag vertikal (derajat per pixel)")]
    public float touchSensitivityY = 0.10f;

    [Tooltip("Smoothing untuk gerakan drag (0 = instant, 1 = sangat smooth)")]
    [Range(0f, 0.95f)]
    public float dragSmoothing = 0.85f;

    [Header("Clamp Settings")]
    [Tooltip("Batas maksimal rotasi vertikal (atas/bawah)")]
    public float verticalClampAngle = 80f;

    // Internal state
    private bool gyroAvailable = false;
    private Gyroscope gyro;
    private Quaternion gyroRotation = Quaternion.identity;

    // Touch drag offset
    private float dragOffsetX = 0f;
    private float dragOffsetY = 0f;
    private float targetDragOffsetX = 0f;
    private float targetDragOffsetY = 0f;

    // Touch tracking
    private Vector2 lastTouchPosition;
    private bool isDragging = false;

    // For mouse fallback (Editor testing)
    private float mouseX = 0f;
    private float mouseY = 0f;

    // Correction quaternion to align phone coordinate system with Unity
    private Quaternion correctionQuaternion;

    void Start()
    {
        // Coba aktifkan gyroscope
        if (SystemInfo.supportsGyroscope)
        {
            gyro = Input.gyro;
            gyro.enabled = true;
            gyroAvailable = true;
            Debug.Log("[VRCamera] Gyroscope diaktifkan!");
        }
        else
        {
            gyroAvailable = false;
            Debug.LogWarning("[VRCamera] Gyroscope tidak tersedia! Gunakan touch drag saja.");
        }

        // Koreksi agar orientasi HP sesuai dengan Unity coordinate system
        // Phone: X right, Y up, Z out of screen
        // Unity: X right, Y up, Z forward
        correctionQuaternion = Quaternion.Euler(90f, 0f, 0f);

        // Request gyroscope permission di WebGL
#if UNITY_WEBGL && !UNITY_EDITOR
        RequestGyroPermission();
#endif
    }

    void Update()
    {
        Quaternion finalRotation;

        if (gyroAvailable && useGyroscope)
        {
            // Dapatkan rotasi gyroscope
            gyroRotation = GyroToUnity(gyro.attitude);

            // Terapkan koreksi
            Quaternion gyroResult = correctionQuaternion * gyroRotation;

            // Tambahkan drag offset
            Quaternion dragOffset = Quaternion.Euler(-dragOffsetY, dragOffsetX, 0f);
            finalRotation = dragOffset * gyroResult;
        }
        else
        {
            // Fallback: hanya gunakan touch/mouse drag
#if UNITY_EDITOR
            HandleMouseInput();
            finalRotation = Quaternion.Euler(-mouseY, mouseX, 0f);
#else
            finalRotation = Quaternion.Euler(
                -dragOffsetY,
                dragOffsetX,
                0f
            );
#endif
        }

        // Handle touch input
        HandleTouchInput();

        // Smooth drag
        dragOffsetX = Mathf.Lerp(dragOffsetX, targetDragOffsetX, 1f - dragSmoothing);
        dragOffsetY = Mathf.Lerp(dragOffsetY, targetDragOffsetY, 1f - dragSmoothing);

        // Clamp vertical
        dragOffsetY = Mathf.Clamp(dragOffsetY, -verticalClampAngle, verticalClampAngle);
        targetDragOffsetY = Mathf.Clamp(targetDragOffsetY, -verticalClampAngle, verticalClampAngle);

        // Apply rotation
        transform.rotation = finalRotation;
    }

    /// <summary>
    /// Handle touch input untuk drag kamera
    /// </summary>
    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    lastTouchPosition = touch.position;
                    isDragging = true;
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        Vector2 delta = touch.position - lastTouchPosition;
                        targetDragOffsetX += delta.x * touchSensitivityX;
                        targetDragOffsetY += delta.y * touchSensitivityY;
                        lastTouchPosition = touch.position;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isDragging = false;
                    break;
            }
        }
    }

    /// <summary>
    /// Handle mouse input untuk testing di Editor
    /// </summary>
    private void HandleMouseInput()
    {
        if (Input.GetMouseButton(0))
        {
            mouseX += Input.GetAxis("Mouse X") * touchSensitivityX * 10f;
            mouseY += Input.GetAxis("Mouse Y") * touchSensitivityY * 10f;
            mouseY = Mathf.Clamp(mouseY, -verticalClampAngle, verticalClampAngle);
        }
    }

    /// <summary>
    /// Konversi gyroscope attitude ke Unity quaternion
    /// </summary>
    private static Quaternion GyroToUnity(Quaternion q)
    {
        // Konversi dari right-handed (gyro) ke left-handed (Unity)
        return new Quaternion(q.x, q.y, -q.z, -q.w);
    }

    /// <summary>
    /// Reset drag offset (bisa dipanggil dari UI button)
    /// </summary>
    public void ResetDragOffset()
    {
        dragOffsetX = 0f;
        dragOffsetY = 0f;
        targetDragOffsetX = 0f;
        targetDragOffsetY = 0f;
        mouseX = 0f;
        mouseY = 0f;
    }

    /// <summary>
    /// Toggle gyroscope on/off
    /// </summary>
    public void ToggleGyroscope(bool enabled)
    {
        useGyroscope = enabled;
        if (gyroAvailable)
        {
            gyro.enabled = enabled;
        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void RequestGyroPermission();
#else
    private void RequestGyroPermission() { }
#endif
}
