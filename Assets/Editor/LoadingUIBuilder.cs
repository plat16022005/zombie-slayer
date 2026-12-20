using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class LoadingUIBuilder
{
    private const string DockPlatePath = "Assets/Resources/UI/loading_dock_plate.png";
    private const string BarFillPath = "Assets/Resources/UI/loading_bar_fill.png";

    private static readonly Color ColGold = new Color(0.96f, 0.77f, 0.33f, 1f);
    private static readonly Color ColEmerald = new Color(0.18f, 0.76f, 0.48f, 1f);
    private static readonly Color ColObsidian = new Color(0.06f, 0.08f, 0.11f, 1f);
    private static readonly Color ColSilver = new Color(0.83f, 0.86f, 0.91f, 1f);
    private static readonly Color ColMuted = new Color(0.62f, 0.68f, 0.76f, 1f);

    private static Sprite spBg;
    private static Sprite spLogo;
    private static Sprite spCard;
    private static Sprite spBadgeCircle;
    private static Sprite spRibbon;
    private static Sprite spAccentRing;
    private static Sprite spDockPlate;
    private static Sprite spBarFill;
    private static TMP_FontAsset font;

    [MenuItem("Tools/Zombie Slayer/Build Dark Tactical Loading UI")]
    public static void BuildDarkTacticalLoadingUI()
    {
        if (!File.Exists("Assets/Scenes/Loading.unity"))
        {
            Debug.LogError("[LoadingUIBuilder] Missing Assets/Scenes/Loading.unity!");
            return;
        }

        GenerateLoadingTextures();
        LoadAssets();

        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Loading.unity", OpenSceneMode.Single);
        Canvas canvas = Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
        if (canvas == null)
        {
            Debug.LogError("[LoadingUIBuilder] No Canvas found in Loading.unity!");
            return;
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100f;
        }

        // Idempotent cleanup of old Canvas children
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);
        }

        // 1. Backdrop + Vignette
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(canvas.transform, false);
        Stretch(bgObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = spBg;
        bgImg.color = new Color(0.58f, 0.60f, 0.66f, 1f);
        bgImg.preserveAspect = false;
        bgImg.raycastTarget = false;
        AspectRatioFitter bgFitter = bgObj.AddComponent<AspectRatioFitter>();
        bgFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        bgFitter.aspectRatio = 16f / 9f;

        GameObject vignette = CreateBox("VignetteOverlay", canvas.transform, new Color(0.03f, 0.05f, 0.08f, 0.52f));
        Stretch(vignette.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        vignette.GetComponent<Image>().raycastTarget = false;

        // 2. Top Tactical Header Strip
        GameObject header = new GameObject("TopHeader", typeof(RectTransform));
        header.transform.SetParent(canvas.transform, false);
        RectTransform hRt = header.GetComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0f, 1f);
        hRt.anchorMax = new Vector2(1f, 1f);
        hRt.pivot = new Vector2(0.5f, 1f);
        hRt.offsetMin = new Vector2(48f, -70f);
        hRt.offsetMax = new Vector2(-48f, -28f);

        GameObject leftPill = CreateSlicedBox("StatusPill", header.transform, new Color(0.06f, 0.09f, 0.13f, 0.90f), spCard);
        leftPill.GetComponent<Image>().raycastTarget = false;
        RectTransform lpRt = leftPill.GetComponent<RectTransform>();
        lpRt.anchorMin = new Vector2(0f, 0.5f);
        lpRt.anchorMax = new Vector2(0f, 0.5f);
        lpRt.pivot = new Vector2(0f, 0.5f);
        lpRt.anchoredPosition = Vector2.zero;
        lpRt.sizeDelta = new Vector2(520f, 42f);

        GameObject dot = new GameObject("LiveDot", typeof(RectTransform), typeof(Image));
        dot.transform.SetParent(leftPill.transform, false);
        Image dotImg = dot.GetComponent<Image>();
        dotImg.sprite = spBadgeCircle;
        dotImg.color = ColEmerald;
        dotImg.raycastTarget = false;
        RectTransform dRt = dot.GetComponent<RectTransform>();
        dRt.anchorMin = new Vector2(0f, 0.5f);
        dRt.anchorMax = new Vector2(0f, 0.5f);
        dRt.pivot = new Vector2(0f, 0.5f);
        dRt.anchoredPosition = new Vector2(18f, 0f);
        dRt.sizeDelta = new Vector2(12f, 12f);

        TextMeshProUGUI liveTxt = CreateText("Label", leftPill.transform,
            "KẾT NỐI CHIẾN TRƯỜNG  •  ZOMBIE SLAYER", 16, ColSilver, TextAlignmentOptions.Left, FontStyles.Bold);
        liveTxt.characterSpacing = 3f;
        Stretch(liveTxt.rectTransform, 40f, 0f, 16f, 0f);

        GameObject rightPill = CreateSlicedBox("VersionPill", header.transform, new Color(0.06f, 0.09f, 0.13f, 0.90f), spCard);
        rightPill.GetComponent<Image>().raycastTarget = false;
        RectTransform rpRt = rightPill.GetComponent<RectTransform>();
        rpRt.anchorMin = new Vector2(1f, 0.5f);
        rpRt.anchorMax = new Vector2(1f, 0.5f);
        rpRt.pivot = new Vector2(1f, 0.5f);
        rpRt.anchoredPosition = Vector2.zero;
        rpRt.sizeDelta = new Vector2(210f, 42f);

        TextMeshProUGUI verTxt = CreateText("VersionText", rightPill.transform,
            $"PHIÊN BẢN {PlayerSettings.bundleVersion}", 16, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        verTxt.characterSpacing = 2.5f;
        Stretch(verTxt.rectTransform, 10f, 0f, 10f, 0f);

        // 3. Center Hero Focal Area
        GameObject hero = new GameObject("HeroFocal", typeof(RectTransform));
        hero.transform.SetParent(canvas.transform, false);
        RectTransform heroRt = hero.GetComponent<RectTransform>();
        heroRt.anchorMin = new Vector2(0.5f, 0.5f);
        heroRt.anchorMax = new Vector2(0.5f, 0.5f);
        heroRt.pivot = new Vector2(0.5f, 0.5f);
        heroRt.anchoredPosition = new Vector2(0f, 118f);
        heroRt.sizeDelta = new Vector2(720f, 420f);

        GameObject logoObj = new GameObject("Logo", typeof(RectTransform), typeof(Image));
        logoObj.transform.SetParent(hero.transform, false);
        Image logoImg = logoObj.GetComponent<Image>();
        logoImg.sprite = spLogo;
        logoImg.preserveAspect = true;
        logoImg.raycastTarget = false;
        RectTransform logoRt = logoObj.GetComponent<RectTransform>();
        logoRt.anchorMin = new Vector2(0.5f, 0.5f);
        logoRt.anchorMax = new Vector2(0.5f, 0.5f);
        logoRt.pivot = new Vector2(0.5f, 0.5f);
        logoRt.anchoredPosition = new Vector2(0f, 36f);
        logoRt.sizeDelta = new Vector2(600f, 336f);
        Shadow logoShadow = logoObj.AddComponent<Shadow>();
        logoShadow.effectColor = new Color(0f, 0f, 0f, 0.72f);
        logoShadow.effectDistance = new Vector2(0f, -8f);

        GameObject ribbonObj = new GameObject("SubtitleRibbon", typeof(RectTransform), typeof(Image));
        ribbonObj.transform.SetParent(hero.transform, false);
        Image ribImg = ribbonObj.GetComponent<Image>();
        ribImg.sprite = spRibbon;
        ribImg.color = new Color(0.24f, 0.19f, 0.10f, 0.96f);
        ribImg.raycastTarget = false;
        RectTransform ribRt = ribbonObj.GetComponent<RectTransform>();
        ribRt.anchorMin = new Vector2(0.5f, 0.5f);
        ribRt.anchorMax = new Vector2(0.5f, 0.5f);
        ribRt.pivot = new Vector2(0.5f, 0.5f);
        ribRt.anchoredPosition = new Vector2(0f, -158f);
        ribRt.sizeDelta = new Vector2(560f, 46f);

        TextMeshProUGUI ribTxt = CreateText("Label", ribbonObj.transform,
            "CHUẨN BỊ TRIỂN KHAI TÁC CHIẾN", 19, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        ribTxt.characterSpacing = 5f;
        Stretch(ribTxt.rectTransform, 32f, 2f, 32f, 2f);
        AddShadow(ribTxt.gameObject, 1.4f);

        // 4. Bottom Tactical Briefing Dock (Brushed steel plate, NO Unity Outline)
        GameObject dock = new GameObject("TacticalLoadingDock", typeof(RectTransform), typeof(Image));
        dock.transform.SetParent(canvas.transform, false);
        Image dockImg = dock.GetComponent<Image>();
        dockImg.sprite = spDockPlate;
        dockImg.color = Color.white;
        dockImg.raycastTarget = false;
        RectTransform dockRt = dock.GetComponent<RectTransform>();
        dockRt.anchorMin = new Vector2(0f, 0f);
        dockRt.anchorMax = new Vector2(1f, 0f);
        dockRt.pivot = new Vector2(0.5f, 0f);
        dockRt.offsetMin = new Vector2(140f, 42f);
        dockRt.offsetMax = new Vector2(-140f, 258f);

        // Top Status Row
        GameObject statusRow = new GameObject("StatusRow", typeof(RectTransform));
        statusRow.transform.SetParent(dock.transform, false);
        RectTransform srRt = statusRow.GetComponent<RectTransform>();
        srRt.anchorMin = new Vector2(0f, 1f);
        srRt.anchorMax = new Vector2(1f, 1f);
        srRt.pivot = new Vector2(0.5f, 1f);
        srRt.offsetMin = new Vector2(46f, -72f);
        srRt.offsetMax = new Vector2(-46f, -26f);

        GameObject spinObj = new GameObject("SpinnerIcon", typeof(RectTransform), typeof(Image));
        spinObj.transform.SetParent(statusRow.transform, false);
        Image spinImg = spinObj.GetComponent<Image>();
        spinImg.sprite = spAccentRing;
        spinImg.color = ColGold;
        spinImg.preserveAspect = true;
        spinImg.type = Image.Type.Filled;
        spinImg.fillMethod = Image.FillMethod.Radial360;
        spinImg.fillOrigin = (int)Image.Origin360.Top;
        spinImg.fillAmount = 0.72f;
        spinImg.raycastTarget = false;
        RectTransform spinRt = spinObj.GetComponent<RectTransform>();
        spinRt.anchorMin = new Vector2(0f, 0.5f);
        spinRt.anchorMax = new Vector2(0f, 0.5f);
        spinRt.pivot = new Vector2(0.5f, 0.5f);
        spinRt.anchoredPosition = new Vector2(18f, 0f);
        spinRt.sizeDelta = new Vector2(36f, 36f);

        TextMeshProUGUI statusTxt = CreateText("LoadingStatusText", statusRow.transform,
            "Đang đồng bộ hồ sơ chiến binh...", 24, new Color(0.95f, 0.96f, 0.98f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(statusTxt.rectTransform, 50f, 0f, 160f, 0f);
        AddShadow(statusTxt.gameObject, 1.2f);

        TextMeshProUGUI percentTxt = CreateText("ProgressPercentText", statusRow.transform,
            "68%", 34, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
        RectTransform pctRt = percentTxt.rectTransform;
        pctRt.anchorMin = new Vector2(1f, 0f);
        pctRt.anchorMax = new Vector2(1f, 1f);
        pctRt.pivot = new Vector2(1f, 0.5f);
        pctRt.anchoredPosition = Vector2.zero;
        pctRt.sizeDelta = new Vector2(140f, 0f);
        AddShadow(percentTxt.gameObject, 1.5f);

        // Progress Bar Track
        GameObject barTrack = CreateBox("ProgressBarTrack", dock.transform, new Color(0.04f, 0.06f, 0.09f, 1f));
        barTrack.GetComponent<Image>().raycastTarget = false;
        RectTransform btRt = barTrack.GetComponent<RectTransform>();
        btRt.anchorMin = new Vector2(0f, 1f);
        btRt.anchorMax = new Vector2(1f, 1f);
        btRt.pivot = new Vector2(0.5f, 1f);
        btRt.offsetMin = new Vector2(46f, -114f);
        btRt.offsetMax = new Vector2(-46f, -84f);

        // Crisp inner metallic border around progress track
        GameObject trackHighlight = CreateBox("TrackTopBevel", barTrack.transform, new Color(0.96f, 0.77f, 0.33f, 0.25f));
        trackHighlight.GetComponent<Image>().raycastTarget = false;
        RectTransform thRt = trackHighlight.GetComponent<RectTransform>();
        thRt.anchorMin = new Vector2(0f, 1f);
        thRt.anchorMax = new Vector2(1f, 1f);
        thRt.pivot = new Vector2(0.5f, 1f);
        thRt.offsetMin = Vector2.zero;
        thRt.offsetMax = Vector2.zero;
        thRt.sizeDelta = new Vector2(0f, 1.5f);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(barTrack.transform, false);
        Stretch(fillArea.GetComponent<RectTransform>(), 3f, 3f, 3f, 3f);

        GameObject fillObj = new GameObject("ProgressFill", typeof(RectTransform), typeof(Image));
        fillObj.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fillObj.GetComponent<RectTransform>();
        Stretch(fillRt, 0f, 0f, 0f, 0f);
        Image fillImg = fillObj.GetComponent<Image>();
        fillImg.sprite = spBarFill;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImg.fillAmount = 0.68f;
        fillImg.raycastTarget = false;

        Slider slider = barTrack.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.68f;
        slider.fillRect = null;
        slider.handleRect = null;
        slider.targetGraphic = null;

        // Subtle divider line above tip bar
        GameObject div = CreateBox("Divider", dock.transform, new Color(0.96f, 0.77f, 0.33f, 0.16f));
        div.GetComponent<Image>().raycastTarget = false;
        RectTransform divRt = div.GetComponent<RectTransform>();
        divRt.anchorMin = new Vector2(0f, 0f);
        divRt.anchorMax = new Vector2(1f, 0f);
        divRt.pivot = new Vector2(0.5f, 0f);
        divRt.offsetMin = new Vector2(46f, 78f);
        divRt.offsetMax = new Vector2(-46f, 79.5f);

        // Bottom Combat Tip Bar
        GameObject tipBar = new GameObject("CombatTipBar", typeof(RectTransform));
        tipBar.transform.SetParent(dock.transform, false);
        RectTransform tipRt = tipBar.GetComponent<RectTransform>();
        tipRt.anchorMin = new Vector2(0f, 0f);
        tipRt.anchorMax = new Vector2(1f, 0f);
        tipRt.pivot = new Vector2(0.5f, 0f);
        tipRt.offsetMin = new Vector2(46f, 22f);
        tipRt.offsetMax = new Vector2(-46f, 66f);

        GameObject tipTag = CreateSlicedBox("TipTag", tipBar.transform, ColGold, spCard);
        tipTag.GetComponent<Image>().raycastTarget = false;
        RectTransform ttRt = tipTag.GetComponent<RectTransform>();
        ttRt.anchorMin = new Vector2(0f, 0.5f);
        ttRt.anchorMax = new Vector2(0f, 0.5f);
        ttRt.pivot = new Vector2(0f, 0.5f);
        ttRt.anchoredPosition = Vector2.zero;
        ttRt.sizeDelta = new Vector2(184f, 34f);

        TextMeshProUGUI tagLabel = CreateText("Label", tipTag.transform,
            "MẸO CHIẾN ĐẤU", 14, ColObsidian, TextAlignmentOptions.Center, FontStyles.Bold);
        tagLabel.characterSpacing = 2f;
        Stretch(tagLabel.rectTransform, 6f, 0f, 6f, 0f);

        TextMeshProUGUI tipTxt = CreateText("TipText", tipBar.transform,
            "Ưu tiên kết hợp Aura + Con Quay để tự vệ hiệu quả khi quái áp sát.",
            19, ColSilver, TextAlignmentOptions.Left, FontStyles.Normal);
        tipTxt.textWrappingMode = TextWrappingModes.NoWrap;
        tipTxt.overflowMode = TextOverflowModes.Ellipsis;
        Stretch(tipTxt.rectTransform, 202f, 0f, 0f, 0f);

        SetLayerRecursively(canvas.gameObject, 5);

        // Wire onto LoadingManager
        LoadingManager mgr = canvas.GetComponent<LoadingManager>();
        if (mgr == null) mgr = Object.FindFirstObjectByType<LoadingManager>(FindObjectsInactive.Include);
        if (mgr == null) mgr = canvas.gameObject.AddComponent<LoadingManager>();

        SerializedObject so = new SerializedObject(mgr);
        SetObj(so, "loadingText", statusTxt);
        SetObj(so, "progressBar", slider);
        SetObj(so, "progressFillImage", fillImg);
        SetObj(so, "progressText", percentTxt);
        SetObj(so, "tipText", tipTxt);
        SetObj(so, "versionText", verTxt);
        SetObj(so, "spinnerIcon", spinRt);
        SetObj(so, "logoTransform", logoRt);
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(mgr);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[LoadingUIBuilder] Built & saved dark tactical Loading UI successfully!");
    }

    private static void GenerateLoadingTextures()
    {
        Directory.CreateDirectory("Assets/Resources/UI");
        WriteSpritePng(DockPlatePath, CreateDockPlateTexture(1440, 220));
        WriteSpritePng(BarFillPath, CreateBarFillTexture(1024, 36));
        AssetDatabase.Refresh();
    }

    private static Texture2D CreateDockPlateTexture(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[w * h];
        float chamfer = 26f;

        for (int y = 0; y < h; y++)
        {
            float ny = (float)y / (h - 1);
            for (int x = 0; x < w; x++)
            {
                float nx = (float)x / (w - 1);
                // Distance from chamfered octagon-rect boundary
                float dx = Mathf.Min(x, w - 1 - x);
                float dy = Mathf.Min(y, h - 1 - y);
                float cornerDist = (dx + dy) - chamfer;
                float edgeDist = Mathf.Min(Mathf.Min(dx, dy), cornerDist * 0.7071f);

                if (edgeDist < 0f)
                {
                    pixels[y * w + x] = Color.clear;
                    continue;
                }

                float alpha = Mathf.Clamp01(edgeDist * 1.1f);
                // Brushed dark-steel base with subtle vertical sheen
                float brush = Mathf.Sin(y * 1.35f + Mathf.Sin(x * 0.04f) * 2.1f) * 0.008f
                            + Mathf.PerlinNoise(x * 0.02f, y * 0.35f) * 0.022f;
                float vertGrad = Mathf.Lerp(0.055f, 0.115f, ny);
                float topGlow = Mathf.Exp(-Mathf.Pow((1f - ny) * 4.5f, 2f)) * 0.055f;
                float centerWarm = Mathf.Exp(-Mathf.Pow((nx - 0.5f) * 3.0f, 2f)) * topGlow;

                Color col = new Color(
                    vertGrad + brush + centerWarm * 1.15f,
                    vertGrad + 0.012f + brush + centerWarm * 0.85f,
                    vertGrad + 0.028f + brush + centerWarm * 0.25f,
                    0.96f * alpha
                );

                // Hazard chevron shoulders (left & right outer strips)
                if ((x < 28 || x > w - 29) && edgeDist >= 5f)
                {
                    float stripe = Mathf.Repeat((x + y) * 0.085f, 1f);
                    if (stripe < 0.48f)
                        col = Color.Lerp(col, new Color(0.86f, 0.62f, 0.14f, 0.92f), 0.78f);
                    else
                        col = Color.Lerp(col, new Color(0.05f, 0.06f, 0.09f, 0.96f), 0.72f);
                }

                // Beveled steel/gold rim
                if (edgeDist < 2.2f)
                {
                    float rimMix = Mathf.Lerp(0.75f, 1.0f, ny);
                    col = new Color(0.76f * rimMix, 0.58f * rimMix, 0.20f * rimMix, alpha);
                }
                else if (edgeDist < 5.0f)
                {
                    col = Color.Lerp(col, new Color(0.24f, 0.28f, 0.35f, 0.98f * alpha), 0.65f);
                }

                // Top hairline gold glow
                if (y >= h - 6 && y <= h - 3 && dx > 42f && dx < w - 42f)
                {
                    float hg = Mathf.Clamp01(1f - Mathf.Abs(nx - 0.5f) * 2.2f);
                    col = Color.Lerp(col, new Color(1f, 0.82f, 0.36f, 1f), hg * 0.85f);
                }

                pixels[y * w + x] = col;
            }
        }

        // 4 subtle corner rivets
        Vector2[] rivets =
        {
            new Vector2(44f, 22f),
            new Vector2(w - 44f, 22f),
            new Vector2(44f, h - 22f),
            new Vector2(w - 44f, h - 22f)
        };
        foreach (var rv in rivets)
        {
            int r = 5;
            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    int px = Mathf.RoundToInt(rv.x) + dx;
                    int py = Mathf.RoundToInt(rv.y) + dy;
                    if (px < 0 || px >= w || py < 0 || py >= h) continue;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist <= r)
                    {
                        float spec = Mathf.Clamp01((dy - dx) / (r * 2f) + 0.5f);
                        float shade = Mathf.Lerp(0.18f, 0.72f, spec);
                        pixels[py * w + px] = new Color(shade * 1.05f, shade * 0.95f, shade * 0.72f, 1f);
                    }
                }
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D CreateBarFillTexture(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[w * h];
        Color cLeft = new Color(0.72f, 0.39f, 0.03f, 1f);
        Color cMid = new Color(0.96f, 0.72f, 0.18f, 1f);
        Color cRight = new Color(1.00f, 0.90f, 0.56f, 1f);

        for (int y = 0; y < h; y++)
        {
            float ny = (float)y / (h - 1);
            for (int x = 0; x < w; x++)
            {
                float nx = (float)x / (w - 1);
                Color baseCol = nx < 0.65f
                    ? Color.Lerp(cLeft, cMid, nx / 0.65f)
                    : Color.Lerp(cMid, cRight, (nx - 0.65f) / 0.35f);

                // Subtle diagonal energy chevrons
                float stripe = Mathf.Repeat((x - y * 0.9f) * 0.032f, 1f);
                if (stripe < 0.34f)
                    baseCol = Color.Lerp(baseCol, Color.white, 0.14f);

                // Top specular sheen + bottom depth
                if (ny > 0.68f)
                    baseCol = Color.Lerp(baseCol, Color.white, (ny - 0.68f) * 1.1f);
                else if (ny < 0.25f)
                    baseCol = Color.Lerp(baseCol, new Color(0.28f, 0.14f, 0.01f, 1f), (0.25f - ny) * 1.8f);

                pixels[y * w + x] = baseCol;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static void WriteSpritePng(string path, Texture2D tex)
    {
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
    }

    private static void LoadAssets()
    {
        spBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/mainmenu_bg.png");
        spLogo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/image-removebg-preview (1).png");
        spCard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_card_frame.png");
        spBadgeCircle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_badge_circle.png");
        spRibbon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_ribbon_banner.png");
        spAccentRing = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_accent_ring.png");
        spDockPlate = AssetDatabase.LoadAssetAtPath<Sprite>(DockPlatePath);
        spBarFill = AssetDatabase.LoadAssetAtPath<Sprite>(BarFillPath);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    }

    private static GameObject CreateSlicedBox(string name, Transform parent, Color color, Sprite sprite)
    {
        GameObject obj = CreateBox(name, parent, color);
        if (sprite != null)
        {
            Image img = obj.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        return obj;
    }

    private static GameObject CreateBox(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<Image>().color = color;
        return obj;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions align, FontStyles style)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void AddShadow(GameObject obj, float dist)
    {
        Shadow sh = obj.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.80f);
        sh.effectDistance = new Vector2(dist, -dist);
    }

    private static void Stretch(RectTransform rt, float left, float bottom, float right, float top)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void SetLayerRecursively(GameObject obj, int layer)
    {
        if (obj == null) return;
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private static void SetObj(SerializedObject so, string propName, Object val)
    {
        SerializedProperty prop = so.FindProperty(propName);
        if (prop != null) prop.objectReferenceValue = val;
    }
}
