using UnityEngine;

/// <summary>
/// Script untuk merotasi objek 3D menggunakan sentuhan jari di layar.
/// Mendukung:
/// - Drag 1 jari untuk rotasi X/Y
/// - Pinch 2 jari untuk zoom in/out
/// - Double tap untuk reset rotasi
/// - Auto-rotate ketika tidak disentuh
/// Attach script ini ke objek 3D yang ingin dirotasi.
/// </summary>
public class ObjectRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Kecepatan rotasi saat di-drag (derajat per pixel)")]
    public float rotationSpeed = 0.3f;

    [Tooltip("Smoothing rotasi (semakin tinggi = semakin smooth)")]
    [Range(1f, 20f)]
    public float rotationSmoothing = 8f;

    [Tooltip("Inertia setelah melepas jari (0 = no inertia, 1 = max inertia)")]
    [Range(0f, 0.99f)]
    public float inertia = 0.92f;

    [Header("Auto-Rotate")]
    [Tooltip("Aktifkan auto-rotate saat idle")]
    public bool autoRotate = true;

    [Tooltip("Kecepatan auto-rotate (derajat per detik)")]
    public float autoRotateSpeed = 20f;

    [Tooltip("Delay sebelum auto-rotate kembali aktif setelah interaksi (detik)")]
    public float autoRotateDelay = 3f;

    [Header("Zoom Settings")]
    [Tooltip("Aktifkan pinch-to-zoom")]
    public bool enableZoom = true;

    [Tooltip("Sensitivitas zoom")]
    public float zoomSensitivity = 0.01f;

    [Tooltip("Batas zoom minimum (scale)")]
    public float minZoom = 0.3f;

    [Tooltip("Batas zoom maximum (scale)")]
    public float maxZoom = 3f;

    [Header("Axis Lock")]
    [Tooltip("Kunci rotasi di sumbu X")]
    public bool lockX = false;

    [Tooltip("Kunci rotasi di sumbu Y")]
    public bool lockY = false;

    // Internal state
    private Vector2 currentRotationVelocity;
    private Vector2 lastTouchPosition;
    private bool isDragging = false;
    private float lastInteractionTime;
    private Vector3 originalScale;
    private float currentZoom = 1f;

    // Double tap detection
    private float lastTapTime = 0f;
    private float doubleTapThreshold = 0.3f;

    // Saved rotation for reset
    private Quaternion originalRotation;

    void Start()
    {
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
        lastInteractionTime = -autoRotateDelay; // Langsung auto-rotate di awal
    }

    void Update()
    {
        HandleInput();
        ApplyRotation();
        ApplyAutoRotate();
    }

    /// <summary>
    /// Handle semua input (touch + mouse fallback)
    /// </summary>
    private void HandleInput()
    {
#if UNITY_EDITOR
        HandleMouseInput();
#endif
        HandleTouchInput();
    }

    /// <summary>
    /// Handle touch input untuk rotasi dan zoom
    /// </summary>
    private void HandleTouchInput()
    {
        // Pinch zoom dengan 2 jari
        if (Input.touchCount == 2 && enableZoom)
        {
            HandlePinchZoom();
            isDragging = false;
            return;
        }

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    lastTouchPosition = touch.position;
                    isDragging = true;
                    currentRotationVelocity = Vector2.zero;
                    lastInteractionTime = Time.time;

                    // Check double tap
                    if (Time.time - lastTapTime < doubleTapThreshold)
                    {
                        ResetRotation();
                    }
                    lastTapTime = Time.time;
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        Vector2 delta = touch.position - lastTouchPosition;
                        currentRotationVelocity = delta * rotationSpeed;
                        lastTouchPosition = touch.position;
                        lastInteractionTime = Time.time;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isDragging = false;
                    lastInteractionTime = Time.time;
                    break;
            }
        }
    }

    /// <summary>
    /// Handle pinch zoom (2 jari)
    /// </summary>
    private void HandlePinchZoom()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        Vector2 prevPos0 = touch0.position - touch0.deltaPosition;
        Vector2 prevPos1 = touch1.position - touch1.deltaPosition;

        float prevDist = (prevPos0 - prevPos1).magnitude;
        float currentDist = (touch0.position - touch1.position).magnitude;

        float diff = currentDist - prevDist;
        currentZoom += diff * zoomSensitivity;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

        transform.localScale = originalScale * currentZoom;
        lastInteractionTime = Time.time;
    }

    /// <summary>
    /// Mouse input untuk testing di Editor
    /// </summary>
    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastTouchPosition = Input.mousePosition;
            isDragging = true;
            currentRotationVelocity = Vector2.zero;
            lastInteractionTime = Time.time;
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastTouchPosition;
            currentRotationVelocity = delta * rotationSpeed;
            lastTouchPosition = Input.mousePosition;
            lastInteractionTime = Time.time;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            lastInteractionTime = Time.time;
        }

        // Scroll zoom di Editor
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f && enableZoom)
        {
            currentZoom += scroll * 2f;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            transform.localScale = originalScale * currentZoom;
        }
    }

    /// <summary>
    /// Terapkan rotasi dari velocity
    /// </summary>
    private void ApplyRotation()
    {
        if (currentRotationVelocity.sqrMagnitude > 0.001f)
        {
            float rotX = lockX ? 0f : currentRotationVelocity.y;
            float rotY = lockY ? 0f : -currentRotationVelocity.x;

            // Rotasi di world space agar intuitif
            transform.Rotate(Vector3.up, rotY, Space.World);
            transform.Rotate(Vector3.right, rotX, Space.World);

            // Apply inertia (deceleration) saat tidak di-drag
            if (!isDragging)
            {
                currentRotationVelocity *= inertia;

                // Stop jika sudah sangat kecil
                if (currentRotationVelocity.sqrMagnitude < 0.0001f)
                {
                    currentRotationVelocity = Vector2.zero;
                }
            }
        }
    }

    /// <summary>
    /// Auto-rotate saat idle
    /// </summary>
    private void ApplyAutoRotate()
    {
        if (autoRotate && !isDragging &&
            Time.time - lastInteractionTime > autoRotateDelay &&
            currentRotationVelocity.sqrMagnitude < 0.01f)
        {
            transform.Rotate(Vector3.up, autoRotateSpeed * Time.deltaTime, Space.World);
        }
    }

    /// <summary>
    /// Reset rotasi dan zoom ke posisi awal (bisa dipanggil dari UI)
    /// </summary>
    public void ResetRotation()
    {
        transform.rotation = originalRotation;
        currentRotationVelocity = Vector2.zero;
        currentZoom = 1f;
        transform.localScale = originalScale;
        Debug.Log("[ObjectRotator] Rotasi di-reset!");
    }

    /// <summary>
    /// Set kecepatan auto-rotate (bisa dari UI slider)
    /// </summary>
    public void SetAutoRotateSpeed(float speed)
    {
        autoRotateSpeed = speed;
    }

    /// <summary>
    /// Toggle auto-rotate on/off
    /// </summary>
    public void ToggleAutoRotate(bool enabled)
    {
        autoRotate = enabled;
    }
}
