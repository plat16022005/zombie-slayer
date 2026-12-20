using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Enlarges gameplay HUD controls (joystick, combat buttons, top bar, EXP/ammo bars, level-up cards)
/// exclusively on mobile/touch devices so desktop layout stays untouched.
/// </summary>
public class MobileGameplayUIScaler : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int ZS_IsMobileDevice();
#endif

    [SerializeField] private bool forceMobilePreviewInEditor = false;

    private bool applied = false;

    private void Awake()
    {
        if (IsMobileDevice())
        {
            ApplyMobileLayout();
        }
    }

    private void Start()
    {
        if (!applied && IsMobileDevice())
        {
            ApplyMobileLayout();
        }
    }

    private bool IsMobileDevice()
    {
#if UNITY_EDITOR
        if (forceMobilePreviewInEditor) return true;
#endif
        if (Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld)
            return true;

#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            return ZS_IsMobileDevice() == 1;
        }
        catch
        {
            return false;
        }
#else
        return false;
#endif
    }

    private void ApplyMobileLayout()
    {
        applied = true;
        Transform root = transform;

        // 1. Virtual Joystick (bigger pad + knob, hide PC WASD hints)
        Transform joyTr = root.Find("Fixed Joystick");
        if (joyTr is RectTransform joyRt)
        {
            joyRt.sizeDelta = new Vector2(340f, 340f);
            joyRt.anchoredPosition = new Vector2(232f, 206f);

            Transform handleTr = joyTr.Find("Handle");
            if (handleTr is RectTransform hRt)
                hRt.sizeDelta = new Vector2(132f, 132f);

            string[] wasd = { "W", "A", "S", "D" };
            foreach (string keyName in wasd)
            {
                Transform k = joyTr.Find(keyName);
                if (k != null) k.gameObject.SetActive(false);
            }
        }

        // 2. Combat buttons (Shot, Boom, Dash, Switch) + hide KeyBadge/HotkeyBadge
        ResizeCombatButton(root, "Shot",   new Vector2(216f, 216f), new Vector2(-162f, 228f), 0.72f, 0.46f, false);
        ResizeCombatButton(root, "Boom",   new Vector2(154f, 154f), new Vector2(-132f, 448f), 0.80f, 0.80f, true);
        ResizeCombatButton(root, "Dash",   new Vector2(154f, 154f), new Vector2(-354f, 372f), 0.80f, 0.80f, true);
        ResizeCombatButton(root, "Switch", new Vector2(132f, 132f), new Vector2(-376f, 184f), 0.58f, 0.58f, false);

        // 3. Ammo HUD & EXP Bar
        Transform ammoTr = root.Find("AmmoHUD");
        if (ammoTr is RectTransform ammoRt)
        {
            ammoRt.localScale = new Vector3(1.22f, 1.22f, 1f);
            ammoRt.anchoredPosition = new Vector2(-196f, 62f);
        }

        Transform expTr = root.Find("ExpBar");
        if (expTr is RectTransform expRt)
        {
            expRt.sizeDelta = new Vector2(660f, 52f);
            expRt.anchoredPosition = new Vector2(0f, 52f);
        }

        // 4. Top Bar (HPBar, Wave Banner "Image", MatchStatsHUD, Settings "Button", Boss Bar)
        Transform hpTr = root.Find("HPBar");
        if (hpTr is RectTransform hpRt)
        {
            hpRt.localScale = new Vector3(1.20f, 1.20f, 1f);
            hpRt.anchoredPosition = new Vector2(298f, -64f);
        }

        Transform bannerTr = root.Find("Image");
        if (bannerTr is RectTransform bannerRt)
        {
            bannerRt.localScale = new Vector3(1.18f, 1.18f, 1f);
            bannerRt.anchoredPosition = new Vector2(0f, -64f);
        }

        Transform statsTr = root.Find("MatchStatsHUD");
        if (statsTr is RectTransform statsRt)
        {
            statsRt.localScale = new Vector3(1.18f, 1.18f, 1f);
            statsRt.anchoredPosition = new Vector2(-134f, -64f);
        }

        Transform settingsBtnTr = root.Find("Button");
        if (settingsBtnTr is RectTransform settingsRt)
        {
            settingsRt.sizeDelta = new Vector2(96f, 96f);
            settingsRt.anchoredPosition = new Vector2(-72f, -64f);
        }

        Transform bossTr = root.Find("HpBossBar");
        if (bossTr is RectTransform bossRt)
        {
            bossRt.localScale = new Vector3(1.12f, 1.12f, 1f);
            bossRt.anchoredPosition = new Vector2(0f, -166f);
        }

        // 5. Gently enlarge SelectCard cards & hide PC hotkey badges on mobile
        Transform selectCardTr = root.Find("SelectCard");
        if (selectCardTr != null)
        {
            Button[] cardButtons = selectCardTr.GetComponentsInChildren<Button>(true);
            foreach (Button btn in cardButtons)
            {
                Transform hk = btn.transform.Find("HotkeyBadge");
                if (hk != null)
                {
                    hk.gameObject.SetActive(false);
                    btn.transform.localScale = new Vector3(1.08f, 1.08f, 1f);
                }
            }
        }
    }

    private static void ResizeCombatButton(
        Transform root,
        string btnName,
        Vector2 size,
        Vector2 anchoredPos,
        float iconWFrac,
        float iconHFrac,
        bool scaleIconToCircle)
    {
        Transform tr = root.Find(btnName);
        if (!(tr is RectTransform rt)) return;

        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;

        Transform iconTr = tr.Find("Icon") ?? tr.Find("Image");
        if (iconTr is RectTransform iconRt)
        {
            iconRt.sizeDelta = new Vector2(size.x * iconWFrac, size.y * iconHFrac);
        }

        Transform keyBadge = tr.Find("KeyBadge");
        if (keyBadge != null) keyBadge.gameObject.SetActive(false);

        Transform hotkeyBadge = tr.Find("HotkeyBadge");
        if (hotkeyBadge != null) hotkeyBadge.gameObject.SetActive(false);
    }
}
