using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
    public Soldier player;
    public Joystick joystick;
    private float horizontalInput;
    private float verticalInput;

    [Header("PC Controls")]
    [SerializeField] private bool useMouseAim = true;
    [SerializeField] private bool allowHoldToFire = true;

    [Header("UI")]
    public TMPro.TextMeshProUGUI fpsText;

    private float fpsUpdateInterval = 0.5f; // Cập nhật FPS nửa giây một lần
    private float fpsAccumulator = 0f;
    private int fpsFrames = 0;
    private float fpsTimeLeft;
    private bool pointerDownStartedOnUI = false;
    private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>();

    void Start()
    {
        fpsTimeLeft = fpsUpdateInterval;
    }

    public void Fire()
    {
        if (player == null || Time.timeScale == 0f) return;
        player.Attack();
    }

    public void SwitchWeapon()
    {
        if (player == null || Time.timeScale == 0f) return;
        player.SwitchToNextWeapon();
    }

    public void ThrowBoom()
    {
        if (player == null || Time.timeScale == 0f) return;
        player.ThrowBoom();
    }

    public void Dash()
    {
        if (player == null || Time.timeScale == 0f) return;
        player.Dash();
    }

    void Update()
    {
        // Tự động đồng bộ: Hễ game dừng (TimeScale = 0) thì toàn bộ âm thanh sẽ tự động dừng
        AudioListener.pause = (Time.timeScale == 0f);

        // 🧮 Tính toán FPS
        fpsTimeLeft -= Time.unscaledDeltaTime;
        fpsAccumulator += Time.unscaledDeltaTime;
        fpsFrames++;

        if (fpsTimeLeft <= 0.0)
        {
            float currentFps = fpsFrames / fpsAccumulator;
            if (fpsText != null)
                fpsText.text = $"FPS: {Mathf.RoundToInt(currentFps)}";
            
            fpsTimeLeft = fpsUpdateInterval;
            fpsAccumulator = 0.0f;
            fpsFrames = 0;
        }

        // ⏸️ ESC để mở / đóng Setting ngay cả khi đang Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PlayerUIManager.Instance?.ToggleSettingPanel();
        }

        if (player == null) return;

        // Khóa điều khiển gameplay khi game đang pause / mở panel UI
        if (Time.timeScale == 0f)
        {
            pointerDownStartedOnUI = false;
            player.InputMove(0f, 0f);
            if (joystick != null) joystick.SetExternalVisualInput(Vector2.zero);
            return;
        }

        // Track whether the current mouse click began on a UI element / joystick / hold button
        if (Input.GetMouseButtonDown(0))
        {
            pointerDownStartedOnUI = IsPointerOverUI()
                || (joystick != null && joystick.IsDragging)
                || HoldButtonTrigger.IsAnyButtonHeld;
        }
        if (!Input.GetMouseButton(0))
        {
            pointerDownStartedOnUI = false;
        }

        // 🕹️ Lấy Input di chuyển (Kết hợp Virtual Joystick + Bàn phím WASD / Mũi tên)
        float joyX = joystick != null ? joystick.Horizontal : 0f;
        float joyY = joystick != null ? joystick.Vertical : 0f;
        float keyX = Input.GetAxisRaw("Horizontal");
        float keyY = Input.GetAxisRaw("Vertical");

        Vector2 combinedMove = new Vector2(joyX + keyX, joyY + keyY);
        if (combinedMove.sqrMagnitude > 1f)
            combinedMove.Normalize();

        horizontalInput = combinedMove.x;
        verticalInput = combinedMove.y;
        player.InputMove(horizontalInput, verticalInput);
        if (joystick != null) joystick.SetExternalVisualInput(combinedMove);

        // 🎯 BẮN: Chuột trái (ngắm theo chuột) hoặc J / Space (tự ngắm mục tiêu gần nhất)
        // Trên điện thoại (Input.touchCount > 0) hoặc khi nhấn/kéo UI (Joystick, nút kỹ năng), KHÔNG tự bắn
        bool blockedByUI = IsPointerOverUI()
            || pointerDownStartedOnUI
            || (joystick != null && joystick.IsDragging)
            || HoldButtonTrigger.IsAnyButtonHeld;
        bool mouseFire = Input.touchCount == 0 && (allowHoldToFire ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0));
        if (mouseFire && !blockedByUI)
        {
            if (useMouseAim && TryGetMouseWorldPosition(out Vector2 aimPos))
                player.AttackAt(aimPos);
            else
                player.Attack();
        }

        bool keyFire = allowHoldToFire
            ? (Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.Space))
            : (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.Space));
        if (keyFire)
        {
            player.Attack();
        }

        // 💣 Ném BOOM: Chuột phải (theo con trỏ) hoặc I / G (tự ngắm)
        if (Input.touchCount == 0 && Input.GetMouseButtonDown(1) && !blockedByUI)
        {
            if (useMouseAim && TryGetMouseWorldPosition(out Vector2 boomPos))
                player.ThrowBoomAt(boomPos);
            else
                player.ThrowBoom();
        }

        if (Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.G))
        {
            player.ThrowBoom();
        }

        // 💨 DASH: U, Left Shift hoặc Right Shift
        if (Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            player.Dash();
        }

        // 🔫 CHUYỂN SÚNG: Q / E, Cuộn chuột, hoặc phím số 1 / 2 / 3
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E) || scroll > 0f)
        {
            player.SwitchToNextWeapon();
        }
        else if (scroll < 0f)
        {
            player.SwitchToPreviousWeapon();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            player.SwitchToWeapon(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            player.SwitchToWeapon(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            player.SwitchToWeapon(2);

        // ⚡ NẠP ĐẠN: R
        if (Input.GetKeyDown(KeyCode.R))
        {
            player.ReloadCurrentWeapon();
        }

        // Debug UI
        if (Time.frameCount % 30 == 0)  // Hiển thị mỗi 0.5 giây
        {
            Debug.Log($"[{player.GetCurrentWeaponName()}] Đạn: {player.GetCurrentAmmo()}");
        }
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        if (EventSystem.current.IsPointerOverGameObject()) return true;

        for (int i = 0; i < Input.touchCount; i++)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                return true;
        }

        uiRaycastResults.Clear();
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        EventSystem.current.RaycastAll(pointerData, uiRaycastResults);
        if (uiRaycastResults.Count > 0)
            return true;

        return false;
    }

    private bool TryGetMouseWorldPosition(out Vector2 worldPos)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            worldPos = Vector2.zero;
            return false;
        }

        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = Mathf.Abs(cam.transform.position.z);
        Vector3 world = cam.ScreenToWorldPoint(mouseScreen);
        worldPos = new Vector2(world.x, world.y);
        return true;
    }
}
