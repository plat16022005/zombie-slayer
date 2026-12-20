using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GameplayDarkUIBuilder
{
    private const string CanvasPrefabGuid = "3d4ecf3718f0f9f4298666f37359bb9b";

    private static readonly Color ColBackdrop    = new Color(0.01f, 0.015f, 0.025f, 0.86f);
    private static readonly Color ColPanel       = new Color(0.06f, 0.08f, 0.11f, 0.96f);
    private static readonly Color ColPanelDark   = new Color(0.04f, 0.055f, 0.08f, 0.96f);
    private static readonly Color ColPanelDefeat = new Color(0.09f, 0.05f, 0.06f, 0.97f);
    private static readonly Color ColPanelBoss   = new Color(0.10f, 0.04f, 0.05f, 0.96f);
    private static readonly Color ColHeader      = new Color(0.09f, 0.12f, 0.17f, 1f);
    private static readonly Color ColTrack       = new Color(0.03f, 0.045f, 0.07f, 0.96f);
    private static readonly Color ColCardInner   = new Color(0.05f, 0.07f, 0.10f, 0.94f);
    private static readonly Color ColBorder      = new Color(0.32f, 0.38f, 0.48f, 0.85f);
    private static readonly Color ColGold        = new Color(0.96f, 0.72f, 0.18f, 1f);
    private static readonly Color ColGoldBtn     = new Color(0.84f, 0.54f, 0.07f, 1f);
    private static readonly Color ColAmber       = new Color(0.98f, 0.45f, 0.09f, 1f);
    private static readonly Color ColEmerald     = new Color(0.13f, 0.77f, 0.37f, 1f);
    private static readonly Color ColEmeraldBtn  = new Color(0.10f, 0.62f, 0.36f, 1f);
    private static readonly Color ColCyan        = new Color(0.22f, 0.74f, 0.97f, 1f);
    private static readonly Color ColCrimson     = new Color(0.86f, 0.15f, 0.15f, 1f);
    private static readonly Color ColCrimsonBtn  = new Color(0.72f, 0.16f, 0.16f, 1f);
    private static readonly Color ColSteel       = new Color(0.58f, 0.64f, 0.72f, 1f);
    private static readonly Color ColMuted       = new Color(0.70f, 0.75f, 0.84f, 1f);
    private static readonly Color ColCooldown    = new Color(0.02f, 0.03f, 0.05f, 0.88f);

    private static Sprite spPanel;
    private static Sprite spCard;
    private static Sprite spBtn;
    private static Sprite spBar;
    private static Sprite spCircleBtn;
    private static Sprite spAccentRing;
    private static Sprite spCooldownMask;
    private static Sprite spJoyRing;
    private static Sprite spJoyKnob;
    private static Sprite spBloodVignette;
    private static Sprite spCardBuff;
    private static Sprite spCardSkill;
    private static Sprite spSliderKnob;
    private static Sprite spVictoryPlate;
    private static Sprite spDefeatPlate;
    private static Sprite spRibbonBanner;

    private static Sprite spHeart;
    private static Sprite spAmmo;
    private static Sprite spSettings;
    private static Sprite spSwitch;
    private static Sprite spVictory;
    private static Sprite spDefeat;
    private static Sprite spBossAlert;
    private static Sprite spLeaderboard;
    private static Sprite spCoin;
    private static Sprite spBoomExisting;
    private static Sprite spDashExisting;
    private static TMP_FontAsset font;

    [MenuItem("Tools/Zombie Slayer/Build Dark Gameplay UI in Canvas Prefab")]
    public static void BuildDarkGameplayUI()
    {
        LoadAssets();

        string prefabPath = AssetDatabase.GUIDToAssetPath(CanvasPrefabGuid);
        if (string.IsNullOrEmpty(prefabPath) || !File.Exists(prefabPath))
            prefabPath = "Assets/Prefabs/Cần thiết/Canvas.prefab";

        if (!File.Exists(prefabPath))
        {
            Debug.LogError($"[GameplayDarkUIBuilder] Canvas prefab not found: {prefabPath}");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            PlayerUIManager uiMgr = root.GetComponent<PlayerUIManager>() ?? root.GetComponentInChildren<PlayerUIManager>(true);
            LevelUpManager lvlMgr = root.GetComponentInChildren<LevelUpManager>(true);
            if (uiMgr == null)
            {
                Debug.LogError("[GameplayDarkUIBuilder] PlayerUIManager not found on Canvas.prefab!");
                return;
            }

            // Cache existing critical object references BEFORE touching hierarchy
            SerializedObject soUI = new SerializedObject(uiMgr);
            Image hpFillRef       = GetObj<Image>(soUI, "hpFillImage");
            TMP_Text hpTextRef    = GetObj<TMP_Text>(soUI, "hpText");
            Image expFillRef      = GetObj<Image>(soUI, "expFillImage");
            TMP_Text levelTextRef = GetObj<TMP_Text>(soUI, "levelText");
            TMP_Text ammoTextRef  = GetObj<TMP_Text>(soUI, "ammoText");
            Image weaponIconRef   = GetObj<Image>(soUI, "weaponIconImage");
            Image gunCdImgRef     = GetObj<Image>(soUI, "gunCooldownImage");
            TMP_Text gunCdTxtRef  = GetObj<TMP_Text>(soUI, "gunCooldownText");
            Image boomCdImgRef    = GetObj<Image>(soUI, "boomCooldownImage");
            TMP_Text boomCdTxtRef = GetObj<TMP_Text>(soUI, "boomCooldownText");
            Image dashCdImgRef    = GetObj<Image>(soUI, "dashCooldownImage");
            TMP_Text dashCdTxtRef = GetObj<TMP_Text>(soUI, "dashCooldownText");
            Image bossWarnRef     = GetObj<Image>(soUI, "bossWarningOverlay");
            Image bloodOverlayRef = GetObj<Image>(soUI, "playerBloodOverlay");
            GameObject bossPanelRef = GetObj<GameObject>(soUI, "bossHealthPanel");
            Image bossHpFillRef   = GetObj<Image>(soUI, "bossHpFillImage");
            TMP_Text bossHpTxtRef = GetObj<TMP_Text>(soUI, "bossHpText");
            TMP_Text bossNameRef  = GetObj<TMP_Text>(soUI, "bossNameText");
            Image bossAvatarRef   = GetObj<Image>(soUI, "bossAvatarImage");
            GameObject objPanelRef = GetObj<GameObject>(soUI, "levelObjectivePanel");
            TMP_Text objTextRef   = GetObj<TMP_Text>(soUI, "levelObjectiveText");
            GameObject vicPanelRef = GetObj<GameObject>(soUI, "victoryPanel");
            GameObject defPanelRef = GetObj<GameObject>(soUI, "gameOverPanel");
            TMP_Text vicGoldRef   = GetObj<TMP_Text>(soUI, "victoryGoldText");
            TMP_Text progTextRef  = GetObj<TMP_Text>(soUI, "levelProgressText");
            GameObject setPanelRef = GetObj<GameObject>(soUI, "settingPanel");
            Slider bgmSliderRef   = GetObj<Slider>(soUI, "bgmSlider");
            Slider sfxSliderRef   = GetObj<Slider>(soUI, "sfxSlider");

            // 1. CanvasScaler
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                scaler.referencePixelsPerUnit = 100f;
            }

            // 2. HPBar (Top-Left)
            RebuildHPBar(root.transform, soUI, hpFillRef, hpTextRef);

            // 3. Top-Center Level Progress Banner
            RebuildLevelProgressBanner(root.transform, progTextRef);

            // 4. Settings Button & MatchStatsHUD (Top-Right aligned row)
            RebuildSettingsButton(root.transform);
            RebuildMatchStatsHUD(root.transform, soUI);

            // 5. Boss HP Bar (Top-Center below banner)
            RebuildBossBar(bossPanelRef, bossHpFillRef, bossHpTxtRef, bossNameRef, bossAvatarRef);

            // 6. Fixed Joystick (Bottom-Left)
            RebuildJoystick(root.transform);

            // 7. ExpBar (Bottom-Center)
            RebuildExpBar(root.transform, expFillRef, levelTextRef);

            // 8. Combat Action Cluster (Bottom-Right) + AmmoHUD
            RebuildAmmoHUD(root.transform, ammoTextRef);
            RebuildCombatButton(root.transform, "Shot", new Vector2(-124f, 174f), 152f, ColGold,
                weaponIconRef, gunCdImgRef, gunCdTxtRef, "J", isExistingRoundArt: false);
            RebuildCombatButton(root.transform, "Boom", new Vector2(-106f, 336f), 112f, ColAmber,
                null, boomCdImgRef, boomCdTxtRef, "I", isExistingRoundArt: true, overrideIcon: spBoomExisting);
            RebuildCombatButton(root.transform, "Dash", new Vector2(-260f, 280f), 112f, ColCyan,
                null, dashCdImgRef, dashCdTxtRef, "U", isExistingRoundArt: true, overrideIcon: spDashExisting);
            RebuildCombatButton(root.transform, "Switch", new Vector2(-274f, 144f), 88f, ColSteel,
                null, null, null, "Q", isExistingRoundArt: false, overrideIcon: spSwitch);

            // 9. Overlays
            RebuildOverlays(bloodOverlayRef, bossWarnRef);

            // 10. Level Objective Briefing Panel
            RebuildObjectivePanel(objPanelRef, objTextRef, uiMgr);

            // 11. Settings Modal
            RebuildSettingsModal(setPanelRef, bgmSliderRef, sfxSliderRef);

            // 12. Victory & Defeat Modals (Handcrafted Battle Dossier Plates + 3 Stat Cards + Dual Buttons)
            RebuildVictoryModal(vicPanelRef, vicGoldRef, uiMgr, soUI);
            RebuildDefeatModal(defPanelRef, uiMgr, soUI);
            soUI.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(uiMgr);

            // 13. SelectCard Level-Up Modal
            if (lvlMgr != null)
                RebuildSelectCardModal(lvlMgr);

            // Enforce clean sibling ordering so popups render above HUD
            EnsurePopupSiblingOrder(root.transform);

            // Ensure Layer 5 (UI) on UI children only (never touch GameController, Virtual Camera, Scenario, InfiniteObjectSpawn, Audio Source)
            string[] uiRoots = {
                "Fixed Joystick", "ExpBar", "Shot", "Boom", "Switch", "Dash",
                "HPBar", "AmmoHUD", "Image", "Button", "HpBossBar",
                "BossWarningOverlay", "TakeDame", "MatchStatsHUD",
                "Panel", "PanelVictory", "PanelDefeat", "SelectCard", "PanelSetting"
            };
            foreach (string n in uiRoots)
            {
                Transform tr = root.transform.Find(n);
                if (tr != null) SetLayerRecursively(tr.gameObject, 5);
            }

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Debug.Log($"[GameplayDarkUIBuilder] Successfully rebuilt Dark Tactical Gameplay UI in '{prefabPath}'!");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [MenuItem("Tools/Zombie Slayer/Fix Gameplay Prefabs & Level Scenarios")]
    public static void FixGameplayPrefabsAndLevels()
    {
        // 1. Background prefab sortingOrder = -100
        SetPrefabSorting("Assets/Prefabs/Background.prefab", "Default", -100, false);

        // 2. EXP gems above background
        for (int i = 1; i <= 6; i++)
            SetPrefabSorting($"Assets/Prefabs/EXP/EXP{i}.prefab", "Default", 5, false);

        // 3. Skills, projectiles, and boom sorting layers + Kinematic Rigidbodies where needed
        SetPrefabSorting("Assets/Prefabs/Bullet.prefab", "Effect", 4, true);
        SetPrefabSorting("Assets/Prefabs/Boom.prefab", "Effect", 6, true);
        SetPrefabSorting("Assets/Prefabs/Skill/Plane.prefab", "Effect", 15, true);

        // Landmine: visible scale & safe trigger radius
        EditPrefab("Assets/Prefabs/Skill/Landmine.prefab", go =>
        {
            go.transform.localScale = new Vector3(0.22f, 0.22f, 1f);
            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sr.sortingLayerName = "Default";
                sr.sortingOrder = 6;
            }
            var col = go.GetComponent<CircleCollider2D>();
            if (col != null)
            {
                col.isTrigger = true;
                col.radius = 1.5f;
            }
        });

        // Aura particle renderer sorting order above Background
        EditPrefab("Assets/Prefabs/Skill/AuraSkill.prefab", go =>
        {
            var aura = go.GetComponent<AuraSkill>();
            if (aura != null && aura.auraParticlePrefab != null)
            {
                string psPath = AssetDatabase.GetAssetPath(aura.auraParticlePrefab.gameObject);
                if (!string.IsNullOrEmpty(psPath))
                {
                    EditPrefab(psPath, psGo =>
                    {
                        foreach (var pr in psGo.GetComponentsInChildren<ParticleSystemRenderer>(true))
                        {
                            pr.sortingLayerName = "Default";
                            pr.sortingOrder = 8;
                        }
                    });
                }
            }
        });

        // ConQuay (Spinner): sorting Effect:5 + Kinematic Rigidbody2D so OnTriggerStay2D never sleeps
        EditPrefab("Assets/Prefabs/Skill/ConQuay.prefab", go =>
        {
            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sr.sortingLayerName = "Effect";
                sr.sortingOrder = 5;
            }
            var col = go.GetComponent<CircleCollider2D>();
            if (col != null) col.isTrigger = true;
            var rb = go.GetComponent<Rigidbody2D>();
            if (rb == null) rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        });

        // UAV: sorting Effect:8 + Kinematic Rigidbody2D
        EditPrefab("Assets/Prefabs/Skill/UAV.prefab", go =>
        {
            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sr.sortingLayerName = "Effect";
                sr.sortingOrder = 8;
            }
            var rb = go.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.gravityScale = 0f;
            }
        });

        // 4. Player.prefab MagnetField isTrigger = true (fixes Level3)
        EditPrefab("Assets/Prefabs/Player.prefab", go =>
        {
            var mf = go.GetComponentInChildren<MagnetField>(true);
            if (mf != null)
            {
                var col = mf.GetComponent<CircleCollider2D>();
                if (col != null) col.isTrigger = true;
            }
        });

        // 5. Fix Scenario assignments for all 3 levels (Level1=SurviveTime/Lv1, Level2=KillAllZombies/Lv3, Level3=KillBoss/Lv2),
        //    ensure Background sortingOrder = -100 & MagnetField.isTrigger = true across Level1-3
        ZombieScenario lv1Scen = AssetDatabase.LoadAssetAtPath<ZombieScenario>("Assets/Scenario/Lv1.asset");
        ZombieScenario lv2Scen = AssetDatabase.LoadAssetAtPath<ZombieScenario>("Assets/Scenario/Lv2.asset");
        ZombieScenario lv3Scen = AssetDatabase.LoadAssetAtPath<ZombieScenario>("Assets/Scenario/Lv3.asset");
        string[] levels = { "Assets/Scenes/Level1.unity", "Assets/Scenes/Level2.unity", "Assets/Scenes/Level3.unity" };
        foreach (string lvlPath in levels)
        {
            if (!File.Exists(lvlPath)) continue;
            Scene sc = EditorSceneManager.OpenScene(lvlPath, OpenSceneMode.Single);
            bool dirty = false;

            ZombieScenario expectedScenario = null;
            if (lvlPath.EndsWith("Level1.unity")) expectedScenario = lv1Scen;
            else if (lvlPath.EndsWith("Level2.unity")) expectedScenario = lv3Scen; // KillAllZombies
            else if (lvlPath.EndsWith("Level3.unity")) expectedScenario = lv2Scen; // KillBoss

            if (expectedScenario != null)
            {
                var scenMgr = Object.FindFirstObjectByType<ZombieScenarioManager>(FindObjectsInactive.Include);
                if (scenMgr != null && scenMgr.currentScenario != expectedScenario)
                {
                    scenMgr.currentScenario = expectedScenario;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(scenMgr);
                    EditorUtility.SetDirty(scenMgr);
                    dirty = true;
                }
            }

            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (sr.gameObject.name == "Background" && sr.sortingOrder != -100)
                {
                    sr.sortingLayerName = "Default";
                    sr.sortingOrder = -100;
                    EditorUtility.SetDirty(sr);
                    dirty = true;
                }
            }

            var p = Object.FindFirstObjectByType<Soldier>(FindObjectsInactive.Include);
            var mf = p != null ? p.GetComponentInChildren<MagnetField>(true) : null;
            var mfCol = mf != null ? mf.GetComponent<CircleCollider2D>() : null;
            if (mfCol != null && !mfCol.isTrigger)
            {
                mfCol.isTrigger = true;
                EditorUtility.SetDirty(mfCol);
                dirty = true;
            }

            if (dirty)
            {
                EditorSceneManager.MarkSceneDirty(sc);
                EditorSceneManager.SaveScene(sc);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[GameplayDarkUIBuilder] Fixed sorting layers, skill physics, MagnetField trigger, and Level1 scenario!");
    }

    private static void SetPrefabSorting(string path, string layerName, int order, bool includeParticles)
    {
        if (!File.Exists(path)) return;
        EditPrefab(path, go =>
        {
            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sr.sortingLayerName = layerName;
                sr.sortingOrder = order;
            }
            if (includeParticles)
            {
                foreach (var pr in go.GetComponentsInChildren<ParticleSystemRenderer>(true))
                {
                    pr.sortingLayerName = layerName;
                    pr.sortingOrder = order;
                }
            }
        });
    }

    private static void EditPrefab(string path, System.Action<GameObject> edit)
    {
        if (!File.Exists(path))
        {
            Debug.LogWarning($"[GameplayDarkUIBuilder] Prefab missing: {path}");
            return;
        }
        GameObject g = PrefabUtility.LoadPrefabContents(path);
        try
        {
            edit(g);
            PrefabUtility.SaveAsPrefabAsset(g, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(g);
        }
    }

    // =========================================================================
    // TOP BAR HUD
    // =========================================================================
    private static void RebuildHPBar(Transform root, SerializedObject soUI, Image hpFill, TMP_Text hpText)
    {
        Transform hpTr = root.Find("HPBar");
        if (!(hpTr is RectTransform hpRt)) return;

        hpRt.anchorMin = new Vector2(0f, 1f);
        hpRt.anchorMax = new Vector2(0f, 1f);
        hpRt.pivot = new Vector2(0.5f, 0.5f);
        hpRt.anchoredPosition = new Vector2(256f, -56f);
        hpRt.sizeDelta = new Vector2(456f, 62f);

        // Clean background frame on HPBar/Image
        Transform bgTr = hpTr.Find("Image");
        GameObject bgObj = bgTr != null ? bgTr.gameObject : CreateSlicedBox("Image", hpTr, ColPanel, spPanel);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        Stretch(bgRt, 0f, 0f, 0f, 0f);
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = spPanel;
        bgImg.type = Image.Type.Sliced;
        bgImg.color = ColPanel;
        bgImg.raycastTarget = false;
        SetOutline(bgObj, new Color(ColCrimson.r, ColCrimson.g, ColCrimson.b, 0.72f), 1.6f);

        // Park existing references on bgObj BEFORE destroying old HpTrack
        if (hpFill != null) hpFill.transform.SetParent(bgObj.transform, false);
        if (hpText != null) hpText.transform.SetParent(bgObj.transform, false);

        // Ensure HeartBadge
        DestroyChildIfExists(bgObj.transform, "HeartBadge");
        GameObject heartBadge = CreateSlicedBox("HeartBadge", bgObj.transform, ColCardInner, spCard);
        heartBadge.GetComponent<Image>().raycastTarget = false;
        RectTransform hbRt = heartBadge.GetComponent<RectTransform>();
        hbRt.anchorMin = new Vector2(0f, 0.5f);
        hbRt.anchorMax = new Vector2(0f, 0.5f);
        hbRt.pivot = new Vector2(0f, 0.5f);
        hbRt.anchoredPosition = new Vector2(8f, 0f);
        hbRt.sizeDelta = new Vector2(46f, 46f);
        SetOutline(heartBadge, new Color(ColCrimson.r, ColCrimson.g, ColCrimson.b, 0.65f), 1.2f);
        if (spHeart != null)
        {
            Image hIcon = CreateIcon("Icon", heartBadge.transform, spHeart);
            Stretch(hIcon.rectTransform, 6f, 6f, 6f, 6f);
        }

        // Ensure HpTrack
        DestroyChildIfExists(bgObj.transform, "HpTrack");
        GameObject track = CreateSlicedBox("HpTrack", bgObj.transform, ColTrack, spBar);
        track.GetComponent<Image>().raycastTarget = false;
        RectTransform trRt = track.GetComponent<RectTransform>();
        trRt.anchorMin = Vector2.zero;
        trRt.anchorMax = Vector2.one;
        trRt.offsetMin = new Vector2(62f, 11f);
        trRt.offsetMax = new Vector2(-12f, -11f);
        SetOutline(track, new Color(0.28f, 0.34f, 0.44f, 0.75f), 1f);

        // Reparent or recreate hpFill & hpText (always idempotent)
        if (hpFill == null)
        {
            GameObject fObj = new GameObject("HpFill", typeof(RectTransform), typeof(Image));
            fObj.transform.SetParent(track.transform, false);
            hpFill = fObj.GetComponent<Image>();
        }
        else
        {
            hpFill.transform.SetParent(track.transform, false);
            hpFill.gameObject.name = "HpFill";
        }
        hpFill.transform.localScale = Vector3.one;
        hpFill.sprite = spBar;
        hpFill.type = Image.Type.Filled;
        hpFill.fillMethod = Image.FillMethod.Horizontal;
        hpFill.fillOrigin = 0;
        hpFill.fillAmount = 1f;
        hpFill.color = ColCrimson;
        hpFill.raycastTarget = false;
        Stretch(hpFill.rectTransform, 2f, 2f, 2f, 2f);
        SetObj(soUI, "hpFillImage", hpFill);

        if (hpText == null)
        {
            hpText = CreateText("HpText", track.transform, "100 / 100", 22, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        }
        else
        {
            hpText.transform.SetParent(track.transform, false);
            hpText.gameObject.name = "HpText";
            ApplyFont(hpText, 22, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            hpText.text = "100 / 100";
        }
        hpText.transform.localScale = Vector3.one;
        hpText.textWrappingMode = TextWrappingModes.NoWrap;
        Stretch(hpText.rectTransform, 6f, 0f, 6f, 0f);
        SetShadow(hpText.gameObject, 1.5f);
        SetObj(soUI, "hpText", hpText);
    }

    private static void RebuildLevelProgressBanner(Transform root, TMP_Text progText)
    {
        Transform bannerTr = root.Find("Image");
        if (bannerTr == null) return;

        RectTransform rt = bannerTr.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -56f);
        rt.sizeDelta = new Vector2(520f, 62f);

        Image img = bannerTr.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = spPanel;
            img.type = Image.Type.Sliced;
            img.color = ColPanel;
            img.raycastTarget = false;
        }
        SetOutline(bannerTr.gameObject, new Color(ColGold.r, ColGold.g, ColGold.b, 0.85f), 1.6f);

        if (progText != null)
        {
            progText.transform.SetParent(bannerTr, false);
            Stretch(progText.rectTransform, 18f, 6f, 18f, 6f);
            ApplyFont(progText, 26, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            progText.enableAutoSizing = true;
            progText.fontSizeMin = 17;
            progText.fontSizeMax = 28;
            progText.text = "ĐỢT 1  •  00:00";
            SetShadow(progText.gameObject, 1.6f);
        }
    }

    private static void RebuildSettingsButton(Transform root)
    {
        Transform btnTr = root.Find("Button");
        if (!(btnTr is RectTransform rt)) return;

        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-62f, -56f);
        rt.sizeDelta = new Vector2(72f, 72f);

        Image img = btnTr.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = spCircleBtn;
            img.type = Image.Type.Simple;
            img.color = Color.white;
        }
        RemoveComponentIfExists<Outline>(btnTr.gameObject);

        DestroyChildIfExists(btnTr, "AccentRing");
        if (spAccentRing != null)
        {
            Image ring = CreateIcon("AccentRing", btnTr, spAccentRing);
            ring.color = new Color(ColGold.r, ColGold.g, ColGold.b, 0.90f);
            Stretch(ring.rectTransform, -2f, -2f, -2f, -2f);
        }

        Transform icTr = btnTr.Find("Image");
        if (icTr != null)
        {
            Image icImg = icTr.GetComponent<Image>();
            if (icImg != null)
            {
                icImg.sprite = spSettings;
                icImg.preserveAspect = true;
                icImg.color = Color.white;
                icImg.raycastTarget = false;
            }
            RectTransform irt = icTr.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0.5f, 0.5f);
            irt.anchorMax = new Vector2(0.5f, 0.5f);
            irt.anchoredPosition = Vector2.zero;
            irt.sizeDelta = new Vector2(44f, 44f);
            icTr.SetAsLastSibling();
        }
    }

    private static void RebuildMatchStatsHUD(Transform root, SerializedObject soUI)
    {
        Transform oldHud = root.Find("MatchStatsHUD");
        if (oldHud != null) Object.DestroyImmediate(oldHud.gameObject);

        GameObject statsHud = CreateSlicedBox("MatchStatsHUD", root, ColPanel, spCard);
        RectTransform shRt = statsHud.GetComponent<RectTransform>();
        shRt.anchorMin = new Vector2(1f, 1f);
        shRt.anchorMax = new Vector2(1f, 1f);
        shRt.pivot = new Vector2(1f, 0.5f);
        shRt.anchoredPosition = new Vector2(-114f, -56f);
        shRt.sizeDelta = new Vector2(276f, 62f);
        SetOutline(statsHud, new Color(ColGold.r, ColGold.g, ColGold.b, 0.80f), 1.5f);
        statsHud.GetComponent<Image>().raycastTarget = false;

        if (spLeaderboard != null)
        {
            Image icImg = CreateIcon("Icon", statsHud.transform, spLeaderboard);
            RectTransform icRt = icImg.rectTransform;
            icRt.anchorMin = new Vector2(0f, 0.5f);
            icRt.anchorMax = new Vector2(0f, 0.5f);
            icRt.pivot = new Vector2(0f, 0.5f);
            icRt.anchoredPosition = new Vector2(12f, 0f);
            icRt.sizeDelta = new Vector2(42f, 42f);
        }

        TMP_Text killTxt = CreateText("KillText", statsHud.transform, "HẠ GỤC: 0", 19, new Color(1f, 0.45f, 0.45f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        killTxt.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        killTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
        killTxt.rectTransform.offsetMin = new Vector2(64f, 0f);
        killTxt.rectTransform.offsetMax = new Vector2(-12f, -4f);
        killTxt.textWrappingMode = TextWrappingModes.NoWrap;
        SetShadow(killTxt.gameObject, 1.2f);

        TMP_Text scoreTxt = CreateText("ScoreText", statsHud.transform, "ĐIỂM: 0", 19, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
        scoreTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
        scoreTxt.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        scoreTxt.rectTransform.offsetMin = new Vector2(64f, 4f);
        scoreTxt.rectTransform.offsetMax = new Vector2(-12f, 0f);
        scoreTxt.textWrappingMode = TextWrappingModes.NoWrap;
        SetShadow(scoreTxt.gameObject, 1.2f);

        SetObj(soUI, "matchKillText", killTxt);
        SetObj(soUI, "matchScoreText", scoreTxt);
    }

    private static void RebuildBossBar(GameObject bossPanel, Image bossFill, TMP_Text bossHpTxt, TMP_Text bossNameTxt, Image bossAvatar)
    {
        if (bossPanel == null) return;
        RectTransform rt = bossPanel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -148f);
        rt.sizeDelta = new Vector2(740f, 92f);

        // Temporarily park referenced components on bossPanel so legacy black boxes can be cleared cleanly
        if (bossFill != null) bossFill.transform.SetParent(bossPanel.transform, false);
        if (bossHpTxt != null) bossHpTxt.transform.SetParent(bossPanel.transform, false);
        if (bossNameTxt != null) bossNameTxt.transform.SetParent(bossPanel.transform, false);
        if (bossAvatar != null) bossAvatar.transform.SetParent(bossPanel.transform, false);

        for (int i = bossPanel.transform.childCount - 1; i >= 0; i--)
        {
            Transform ch = bossPanel.transform.GetChild(i);
            if ((bossFill != null && ch == bossFill.transform) ||
                (bossHpTxt != null && ch == bossHpTxt.transform) ||
                (bossNameTxt != null && ch == bossNameTxt.transform) ||
                (bossAvatar != null && ch == bossAvatar.transform))
                continue;
            Object.DestroyImmediate(ch.gameObject);
        }

        Image bg = bossPanel.GetComponent<Image>() ?? bossPanel.AddComponent<Image>();
        bg.sprite = spPanel;
        bg.type = Image.Type.Sliced;
        bg.color = ColPanelBoss;
        bg.raycastTarget = false;
        SetOutline(bossPanel, new Color(ColCrimson.r, ColCrimson.g, ColCrimson.b, 0.90f), 2f);

        // Avatar frame
        GameObject avFrame = CreateSlicedBox("BossAvatarBox", bossPanel.transform, ColCardInner, spCard);
        avFrame.GetComponent<Image>().raycastTarget = false;
        RectTransform avRt = avFrame.GetComponent<RectTransform>();
        avRt.anchorMin = new Vector2(0f, 0.5f);
        avRt.anchorMax = new Vector2(0f, 0.5f);
        avRt.pivot = new Vector2(0f, 0.5f);
        avRt.anchoredPosition = new Vector2(12f, 0f);
        avRt.sizeDelta = new Vector2(70f, 70f);
        SetOutline(avFrame, ColCrimson, 1.5f);

        if (bossAvatar != null)
        {
            bossAvatar.transform.SetParent(avFrame.transform, false);
            bossAvatar.transform.localScale = Vector3.one;
            bossAvatar.gameObject.name = "BossAvatar";
            if (spDefeat != null) bossAvatar.sprite = spDefeat;
            bossAvatar.preserveAspect = true;
            bossAvatar.raycastTarget = false;
            Stretch(bossAvatar.rectTransform, 4f, 4f, 4f, 4f);
        }

        if (bossNameTxt != null)
        {
            bossNameTxt.transform.SetParent(bossPanel.transform, false);
            bossNameTxt.transform.localScale = Vector3.one;
            bossNameTxt.gameObject.name = "BossName";
            ApplyFont(bossNameTxt, 23, new Color(1f, 0.52f, 0.44f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
            bossNameTxt.text = "TRÙM ĐỘT BIẾN";
            RectTransform nr = bossNameTxt.rectTransform;
            nr.anchorMin = new Vector2(0f, 1f);
            nr.anchorMax = new Vector2(1f, 1f);
            nr.pivot = new Vector2(0f, 1f);
            nr.offsetMin = new Vector2(98f, -36f);
            nr.offsetMax = new Vector2(-18f, -8f);
            SetShadow(bossNameTxt.gameObject, 1.4f);
        }

        // HP track
        GameObject track = CreateSlicedBox("BossHpTrack", bossPanel.transform, ColTrack, spBar);
        track.GetComponent<Image>().raycastTarget = false;
        RectTransform trRt = track.GetComponent<RectTransform>();
        trRt.anchorMin = new Vector2(0f, 0f);
        trRt.anchorMax = new Vector2(1f, 0f);
        trRt.pivot = new Vector2(0.5f, 0f);
        trRt.offsetMin = new Vector2(98f, 12f);
        trRt.offsetMax = new Vector2(-18f, 50f);
        SetOutline(track, new Color(0.55f, 0.14f, 0.14f, 0.85f), 1.2f);

        if (bossFill != null)
        {
            bossFill.transform.SetParent(track.transform, false);
            bossFill.transform.localScale = Vector3.one;
            bossFill.gameObject.name = "BossHpFill";
            bossFill.sprite = spBar;
            bossFill.type = Image.Type.Filled;
            bossFill.fillMethod = Image.FillMethod.Horizontal;
            bossFill.fillOrigin = 0;
            bossFill.fillAmount = 1f;
            bossFill.color = ColCrimson;
            bossFill.raycastTarget = false;
            Stretch(bossFill.rectTransform, 2f, 2f, 2f, 2f);
        }

        if (bossHpTxt != null)
        {
            bossHpTxt.transform.SetParent(track.transform, false);
            bossHpTxt.transform.localScale = Vector3.one;
            bossHpTxt.gameObject.name = "BossHpText";
            ApplyFont(bossHpTxt, 21, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            bossHpTxt.text = "1000 / 1000";
            Stretch(bossHpTxt.rectTransform, 8f, 0f, 8f, 0f);
            SetShadow(bossHpTxt.gameObject, 1.4f);
        }

        bossPanel.SetActive(false);
    }

    // =========================================================================
    // BOTTOM HUD (JOYSTICK, EXP BAR, AMMO, COMBAT CLUSTER)
    // =========================================================================
    private static void RebuildJoystick(Transform root)
    {
        Transform joyTr = root.Find("Fixed Joystick");
        if (!(joyTr is RectTransform rt)) return;

        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(172f, 162f);
        rt.sizeDelta = new Vector2(236f, 236f);

        Image baseImg = joyTr.GetComponent<Image>();
        if (baseImg != null)
        {
            baseImg.sprite = spJoyRing;
            baseImg.type = Image.Type.Simple;
            baseImg.color = Color.white;
        }

        Transform handleTr = joyTr.Find("Handle");
        if (handleTr is RectTransform hRt)
        {
            hRt.anchoredPosition = Vector2.zero;
            hRt.sizeDelta = new Vector2(92f, 92f);
            Image hImg = handleTr.GetComponent<Image>();
            if (hImg != null)
            {
                hImg.sprite = spJoyKnob;
                hImg.type = Image.Type.Simple;
                hImg.color = Color.white;
            }
        }

        (string name, Vector2 pos)[] keys = {
            ("W", new Vector2(0f, 106f)),
            ("S", new Vector2(0f, -106f)),
            ("D", new Vector2(106f, 0f)),
            ("A", new Vector2(-106f, 0f))
        };
        foreach (var k in keys)
        {
            Transform kTr = joyTr.Find(k.name);
            if (!(kTr is RectTransform kRt)) continue;
            kRt.anchoredPosition = k.pos;
            kRt.sizeDelta = new Vector2(32f, 32f);
            Image kImg = kTr.GetComponent<Image>();
            if (kImg != null)
            {
                kImg.sprite = spCard;
                kImg.type = Image.Type.Sliced;
                kImg.color = new Color(0.05f, 0.07f, 0.11f, 0.90f);
                kImg.raycastTarget = false;
            }
            SetOutline(kTr.gameObject, new Color(0.42f, 0.50f, 0.62f, 0.72f), 1.1f);
            TMP_Text kt = kTr.GetComponentInChildren<TMP_Text>(true);
            if (kt != null)
            {
                ApplyFont(kt, 16, new Color(0.86f, 0.90f, 0.96f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
                Stretch(kt.rectTransform, 0f, 0f, 0f, 0f);
            }
        }
    }

    private static void RebuildExpBar(Transform root, Image expFill, TMP_Text levelText)
    {
        Transform expTr = root.Find("ExpBar");
        if (!(expTr is RectTransform rt)) return;

        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 44f);
        rt.sizeDelta = new Vector2(780f, 44f);

        if (expFill != null) expFill.transform.SetParent(expTr, false);
        if (levelText != null) levelText.transform.SetParent(expTr, false);

        for (int i = expTr.childCount - 1; i >= 0; i--)
        {
            Transform ch = expTr.GetChild(i);
            if ((expFill != null && ch == expFill.transform) ||
                (levelText != null && ch == levelText.transform))
                continue;
            Object.DestroyImmediate(ch.gameObject);
        }

        // Left level badge
        GameObject lvBadge = CreateSlicedBox("LvBadge", expTr, ColPanel, spCard);
        lvBadge.GetComponent<Image>().raycastTarget = false;
        RectTransform lbRt = lvBadge.GetComponent<RectTransform>();
        lbRt.anchorMin = new Vector2(0f, 0.5f);
        lbRt.anchorMax = new Vector2(0f, 0.5f);
        lbRt.pivot = new Vector2(0f, 0.5f);
        lbRt.anchoredPosition = Vector2.zero;
        lbRt.sizeDelta = new Vector2(106f, 44f);
        SetOutline(lvBadge, ColGold, 1.5f);

        if (levelText != null)
        {
            levelText.transform.SetParent(lvBadge.transform, false);
            levelText.gameObject.name = "LevelText";
            ApplyFont(levelText, 21, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
            levelText.text = "LV.1";
            Stretch(levelText.rectTransform, 4f, 2f, 4f, 2f);
            SetShadow(levelText.gameObject, 1.3f);
        }

        // Right EXP track
        GameObject track = CreateSlicedBox("ExpTrack", expTr, ColTrack, spBar);
        track.GetComponent<Image>().raycastTarget = false;
        RectTransform trRt = track.GetComponent<RectTransform>();
        trRt.anchorMin = Vector2.zero;
        trRt.anchorMax = Vector2.one;
        trRt.offsetMin = new Vector2(114f, 9f);
        trRt.offsetMax = new Vector2(0f, -9f);
        SetOutline(track, new Color(0.28f, 0.34f, 0.44f, 0.85f), 1.2f);

        if (expFill != null)
        {
            expFill.transform.SetParent(track.transform, false);
            expFill.gameObject.name = "ExpFill";
            expFill.sprite = spBar;
            expFill.type = Image.Type.Filled;
            expFill.fillMethod = Image.FillMethod.Horizontal;
            expFill.fillOrigin = 0;
            expFill.fillAmount = 0.35f;
            expFill.color = ColEmerald;
            expFill.raycastTarget = false;
            Stretch(expFill.rectTransform, 2f, 2f, 2f, 2f);
        }
    }

    private static void RebuildAmmoHUD(Transform root, TMP_Text ammoText)
    {
        Transform oldAmmo = root.Find("AmmoHUD");
        Transform oldCount = root.Find("CountBullet");

        GameObject ammoObj = CreateSlicedBox("AmmoHUD", root, ColPanel, spCard);
        ammoObj.GetComponent<Image>().raycastTarget = false;
        RectTransform rt = ammoObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-168f, 48f);
        rt.sizeDelta = new Vector2(238f, 50f);
        SetOutline(ammoObj, new Color(ColGold.r, ColGold.g, ColGold.b, 0.78f), 1.5f);

        if (spAmmo != null)
        {
            Image ic = CreateIcon("AmmoIcon", ammoObj.transform, spAmmo);
            RectTransform icRt = ic.rectTransform;
            icRt.anchorMin = new Vector2(0f, 0.5f);
            icRt.anchorMax = new Vector2(0f, 0.5f);
            icRt.pivot = new Vector2(0f, 0.5f);
            icRt.anchoredPosition = new Vector2(12f, 0f);
            icRt.sizeDelta = new Vector2(34f, 34f);
        }

        if (ammoText != null)
        {
            ammoText.transform.SetParent(ammoObj.transform, false);
            ammoText.gameObject.name = "AmmoText";
            ApplyFont(ammoText, 24, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            ammoText.text = "30 / 30";
            ammoText.rectTransform.anchorMin = Vector2.zero;
            ammoText.rectTransform.anchorMax = Vector2.one;
            ammoText.rectTransform.offsetMin = new Vector2(48f, 2f);
            ammoText.rectTransform.offsetMax = new Vector2(-14f, -2f);
            SetShadow(ammoText.gameObject, 1.4f);
        }

        if (oldAmmo != null) Object.DestroyImmediate(oldAmmo.gameObject);
        if (oldCount != null) Object.DestroyImmediate(oldCount.gameObject);
    }

    private static void RebuildCombatButton(
        Transform root, string btnName, Vector2 anchoredPos, float size, Color accentColor,
        Image existingIconRef, Image cdImgRef, TMP_Text cdTxtRef, string keyLabel,
        bool isExistingRoundArt, Sprite overrideIcon = null)
    {
        Transform tr = root.Find(btnName);
        if (!(tr is RectTransform rt)) return;

        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(size, size);

        Image btnImg = tr.GetComponent<Image>();
        if (btnImg != null)
        {
            btnImg.sprite = spCircleBtn;
            btnImg.type = Image.Type.Simple;
            btnImg.color = Color.white;
        }
        RemoveComponentIfExists<Outline>(tr.gameObject);

        // Find or build primary icon image (idempotent: check "Icon" first, then legacy "Image")
        Image iconImg = existingIconRef;
        if (iconImg == null)
        {
            Transform found = tr.Find("Icon") ?? tr.Find("Image");
            if (found != null) iconImg = found.GetComponent<Image>();
        }
        if (iconImg == null && overrideIcon != null)
        {
            iconImg = CreateIcon("Icon", tr, overrideIcon);
        }

        // Park preserved refs before clearing decorative children
        if (iconImg != null) iconImg.transform.SetParent(tr, false);
        if (cdImgRef != null) cdImgRef.transform.SetParent(tr, false);
        if (cdTxtRef != null) cdTxtRef.transform.SetParent(tr, false);

        for (int i = tr.childCount - 1; i >= 0; i--)
        {
            Transform ch = tr.GetChild(i);
            if ((iconImg != null && ch == iconImg.transform) ||
                (cdImgRef != null && ch == cdImgRef.transform) ||
                (cdTxtRef != null && ch == cdTxtRef.transform))
                continue;
            Object.DestroyImmediate(ch.gameObject);
        }

        // Colored tactical ring
        if (spAccentRing != null)
        {
            Image ring = CreateIcon("AccentRing", tr, spAccentRing);
            ring.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.94f);
            Stretch(ring.rectTransform, -2f, -2f, -2f, -2f);
        }

        // Icon
        if (iconImg != null)
        {
            iconImg.transform.localScale = Vector3.one;
            iconImg.gameObject.name = "Icon";
            if (overrideIcon != null) iconImg.sprite = overrideIcon;
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
            iconImg.raycastTarget = false;
            RectTransform ir = iconImg.rectTransform;
            ir.anchorMin = new Vector2(0.5f, 0.5f);
            ir.anchorMax = new Vector2(0.5f, 0.5f);
            ir.anchoredPosition = Vector2.zero;
            if (isExistingRoundArt)
                ir.sizeDelta = new Vector2(size * 0.80f, size * 0.80f);
            else if (btnName == "Shot")
                ir.sizeDelta = new Vector2(size * 0.72f, size * 0.46f);
            else
                ir.sizeDelta = new Vector2(size * 0.58f, size * 0.58f);
        }

        // Cooldown sweep mask (ready state by default in Edit Mode; PlayerUIManager drives fill/enabled at runtime)
        if (cdImgRef != null)
        {
            cdImgRef.transform.localScale = Vector3.one;
            cdImgRef.gameObject.name = "CooldownMask";
            cdImgRef.sprite = spCooldownMask;
            cdImgRef.type = Image.Type.Filled;
            cdImgRef.fillMethod = Image.FillMethod.Radial360;
            cdImgRef.fillOrigin = 2; // Top
            cdImgRef.fillClockwise = false;
            cdImgRef.fillAmount = 0f;
            cdImgRef.enabled = false;
            cdImgRef.color = ColCooldown;
            cdImgRef.raycastTarget = false;
            Stretch(cdImgRef.rectTransform, 6f, 6f, 6f, 6f);
            cdImgRef.transform.SetAsLastSibling();
        }

        if (cdTxtRef != null)
        {
            cdTxtRef.transform.SetParent(cdImgRef != null ? cdImgRef.transform : tr, false);
            cdTxtRef.transform.localScale = Vector3.one;
            cdTxtRef.gameObject.name = "CooldownText";
            ApplyFont(cdTxtRef, size >= 140f ? 32 : 26, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
            cdTxtRef.text = "";
            cdTxtRef.enabled = false;
            Stretch(cdTxtRef.rectTransform, 4f, 4f, 4f, 4f);
            SetShadow(cdTxtRef.gameObject, 1.8f);
        }

        // Bottom hotkey badge
        float badgeSz = size >= 140f ? 36f : 30f;
        GameObject keyBadge = CreateSlicedBox("KeyBadge", tr, new Color(0.05f, 0.07f, 0.11f, 0.94f), spCard);
        keyBadge.GetComponent<Image>().raycastTarget = false;
        RectTransform kbRt = keyBadge.GetComponent<RectTransform>();
        kbRt.anchorMin = new Vector2(0.5f, 0f);
        kbRt.anchorMax = new Vector2(0.5f, 0f);
        kbRt.pivot = new Vector2(0.5f, 0.5f);
        kbRt.anchoredPosition = new Vector2(0f, 4f);
        kbRt.sizeDelta = new Vector2(badgeSz, badgeSz * 0.86f);
        SetOutline(keyBadge, new Color(accentColor.r, accentColor.g, accentColor.b, 0.85f), 1.2f);
        TMP_Text keyTxt = CreateText("Key", keyBadge.transform, keyLabel, size >= 140f ? 17 : 15, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(keyTxt.rectTransform, 0f, 0f, 0f, 0f);

        // Instant PointerDown response (+ Hold-to-fire for Shot), avoiding duplicate Button.onClick firing
        GameController gc = root.GetComponentInChildren<GameController>(true);
        if (gc != null)
        {
            Button btnComp = tr.GetComponent<Button>();
            if (btnComp != null)
            {
                for (int i = btnComp.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                    UnityEventTools.RemovePersistentListener(btnComp.onClick, i);
                EditorUtility.SetDirty(btnComp);
            }

            HoldButtonTrigger hbt = tr.GetComponent<HoldButtonTrigger>();
            if (hbt == null) hbt = tr.gameObject.AddComponent<HoldButtonTrigger>();
            for (int i = hbt.onPressDown.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(hbt.onPressDown, i);
            for (int i = hbt.onHoldTick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(hbt.onHoldTick, i);

            if (btnName == "Shot")
            {
                hbt.fireWhileHeld = true;
                UnityEventTools.AddPersistentListener(hbt.onPressDown, gc.Fire);
                UnityEventTools.AddPersistentListener(hbt.onHoldTick, gc.Fire);
            }
            else if (btnName == "Boom")
            {
                hbt.fireWhileHeld = false;
                UnityEventTools.AddPersistentListener(hbt.onPressDown, gc.ThrowBoom);
            }
            else if (btnName == "Dash")
            {
                hbt.fireWhileHeld = false;
                UnityEventTools.AddPersistentListener(hbt.onPressDown, gc.Dash);
            }
            else if (btnName == "Switch")
            {
                hbt.fireWhileHeld = false;
                UnityEventTools.AddPersistentListener(hbt.onPressDown, gc.SwitchWeapon);
            }
            EditorUtility.SetDirty(hbt);
        }
    }

    // =========================================================================
    // OVERLAYS
    // =========================================================================
    private static void RebuildOverlays(Image bloodOverlay, Image bossWarn)
    {
        if (bloodOverlay != null)
        {
            bloodOverlay.sprite = spBloodVignette;
            bloodOverlay.type = Image.Type.Simple;
            bloodOverlay.color = new Color(0.86f, 0.08f, 0.08f, 0.72f);
            bloodOverlay.raycastTarget = false;
            Stretch(bloodOverlay.rectTransform, 0f, 0f, 0f, 0f);
            bloodOverlay.gameObject.SetActive(false);
        }

        if (bossWarn != null)
        {
            bossWarn.sprite = spBloodVignette;
            bossWarn.type = Image.Type.Simple;
            bossWarn.color = new Color(0.86f, 0.08f, 0.08f, 0.65f);
            bossWarn.raycastTarget = false;
            Stretch(bossWarn.rectTransform, 0f, 0f, 0f, 0f);
            ClearChildrenImmediate(bossWarn.transform);

            if (spBossAlert != null)
            {
                Image alert = CreateIcon("AlertIcon", bossWarn.transform, spBossAlert);
                alert.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                alert.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                alert.rectTransform.anchoredPosition = new Vector2(0f, 44f);
                alert.rectTransform.sizeDelta = new Vector2(210f, 210f);
            }

            TMP_Text warnTxt = CreateText("WarningText", bossWarn.transform, "CẢNH BÁO! TRÙM ĐANG XUẤT HIỆN!", 34, new Color(1f, 0.80f, 0.25f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
            warnTxt.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            warnTxt.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            warnTxt.rectTransform.anchoredPosition = new Vector2(0f, -92f);
            warnTxt.rectTransform.sizeDelta = new Vector2(920f, 60f);
            SetShadow(warnTxt.gameObject, 2.4f);

            bossWarn.gameObject.SetActive(false);
        }
    }

    // =========================================================================
    // MODALS (OBJECTIVE, SETTING, VICTORY, DEFEAT, SELECTCARD)
    // =========================================================================
    private static void RebuildObjectivePanel(GameObject objPanel, TMP_Text objText, PlayerUIManager uiMgr)
    {
        if (objPanel == null) return;
        StyleBackdrop(objPanel, new Color(0.01f, 0.015f, 0.025f, 0.80f));

        Transform cardTr = objPanel.transform.Find("Image");
        GameObject card = cardTr != null ? cardTr.gameObject : CreateSlicedBox("Image", objPanel.transform, ColPanel, spPanel);
        RectTransform cRt = card.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.anchoredPosition = new Vector2(0f, 24f);
        cRt.sizeDelta = new Vector2(820f, 360f);
        Image cImg = card.GetComponent<Image>();
        cImg.sprite = spPanel;
        cImg.type = Image.Type.Sliced;
        cImg.color = ColPanel;
        SetOutline(card, ColGold, 2f);

        if (objText != null) objText.transform.SetParent(card.transform, false);
        ClearChildrenImmediate(card.transform, objText != null ? objText.transform : null);

        AddTopAccentLine(card.transform, ColGold, 80f);
        TMP_Text hdr = CreateText("Header", card.transform, "NHIỆM VỤ MÀN CHƠI", 27, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(hdr.rectTransform, 32f, -26f, 44f);
        SetShadow(hdr.gameObject, 1.6f);

        if (objText != null)
        {
            objText.transform.SetParent(card.transform, false);
            objText.transform.localScale = Vector3.one;
            objText.gameObject.name = "ObjectiveText";
            ApplyFont(objText, 28, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            objText.enableAutoSizing = true;
            objText.fontSizeMin = 18;
            objText.fontSizeMax = 32;
            objText.text = "Sống sót và tiêu diệt toàn bộ thây ma!";
            Stretch(objText.rectTransform, 44f, 118f, 44f, 82f);
            SetShadow(objText.gameObject, 1.5f);
        }

        // Start button + dismiss hint
        GameObject startBtnObj = CreateSlicedBox("BtnStartNow", card.transform, ColGoldBtn, spBtn);
        RectTransform sbRt = startBtnObj.GetComponent<RectTransform>();
        sbRt.anchorMin = new Vector2(0.5f, 0f);
        sbRt.anchorMax = new Vector2(0.5f, 0f);
        sbRt.pivot = new Vector2(0.5f, 0f);
        sbRt.anchoredPosition = new Vector2(0f, 46f);
        sbRt.sizeDelta = new Vector2(280f, 56f);
        Button startBtn = startBtnObj.AddComponent<Button>();
        startBtn.targetGraphic = startBtnObj.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(startBtn.onClick, uiMgr.DismissLevelObjective);
        TMP_Text sbTxt = CreateText("Label", startBtnObj.transform, "BẮT ĐẦU NGAY", 21, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(sbTxt.rectTransform, 8f, 2f, 8f, 2f);
        SetShadow(sbTxt.gameObject, 1.4f);

        TMP_Text hint = CreateText("Hint", card.transform, "Nhấn bất kỳ đâu hoặc phím Space để vào trận ngay", 15, ColMuted, TextAlignmentOptions.Center, FontStyles.Italic);
        AnchorBottomStretch(hint.rectTransform, 24f, 14f, 24f);

        objPanel.SetActive(false);
    }

    private static void RebuildSettingsModal(GameObject setPanel, Slider bgmSlider, Slider sfxSlider)
    {
        if (setPanel == null) return;
        StyleBackdrop(setPanel, ColBackdrop);

        Transform cardTr = setPanel.transform.Find("Image");
        if (cardTr == null) return;
        GameObject card = cardTr.gameObject;
        RectTransform cRt = card.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.anchoredPosition = Vector2.zero;
        cRt.sizeDelta = new Vector2(760f, 510f);
        Image cImg = card.GetComponent<Image>();
        cImg.sprite = spPanel;
        cImg.type = Image.Type.Sliced;
        cImg.color = ColPanel;
        SetOutline(card, ColGold, 2f);

        // Preserve existing sliders & buttons (with their persistent listeners!)
        Button btnResume = cardTr.Find("Button")?.GetComponent<Button>();
        Button btnMenu   = cardTr.Find("Button (1)")?.GetComponent<Button>();

        var keep = new HashSet<Transform>();
        if (bgmSlider != null) { bgmSlider.transform.SetParent(cardTr, false); keep.Add(bgmSlider.transform); }
        if (sfxSlider != null) { sfxSlider.transform.SetParent(cardTr, false); keep.Add(sfxSlider.transform); }
        if (btnResume != null) { btnResume.transform.SetParent(cardTr, false); keep.Add(btnResume.transform); }
        if (btnMenu != null)   { btnMenu.transform.SetParent(cardTr, false); keep.Add(btnMenu.transform); }

        for (int i = cardTr.childCount - 1; i >= 0; i--)
        {
            Transform ch = cardTr.GetChild(i);
            if (!keep.Contains(ch)) Object.DestroyImmediate(ch.gameObject);
        }

        // Header bar
        GameObject hdrBar = CreateSlicedBox("Header", cardTr, ColHeader, spCard);
        AnchorTopStretch(hdrBar.GetComponent<RectTransform>(), 6f, -6f, 76f);
        hdrBar.GetComponent<Image>().raycastTarget = false;
        if (spSettings != null)
        {
            Image ic = CreateIcon("Icon", hdrBar.transform, spSettings);
            RectTransform irt = ic.rectTransform;
            irt.anchorMin = new Vector2(0f, 0.5f);
            irt.anchorMax = new Vector2(0f, 0.5f);
            irt.pivot = new Vector2(0f, 0.5f);
            irt.anchoredPosition = new Vector2(22f, 0f);
            irt.sizeDelta = new Vector2(44f, 44f);
        }
        TMP_Text title = CreateText("Title", hdrBar.transform, "CÀI ĐẶT CHIẾN ĐẤU", 28, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(title.rectTransform, 80f, 0f, 24f, 0f);
        SetShadow(title.gameObject, 1.5f);

        // Volume rows
        StyleSliderRow(cardTr, bgmSlider, "Nhạc nền", -156f, ColGold);
        StyleSliderRow(cardTr, sfxSlider, "Hiệu ứng âm thanh", -254f, ColEmerald);

        // Action buttons
        StyleModalActionButton(btnResume, new Vector2(-150f, -158f), new Vector2(276f, 68f), ColEmeraldBtn, "TIẾP TỤC");
        StyleModalActionButton(btnMenu,   new Vector2(150f, -158f),  new Vector2(276f, 68f), ColCrimsonBtn, "VỀ CĂN CỨ");

        setPanel.SetActive(false);
    }

    private static void RebuildVictoryModal(GameObject vicPanel, TMP_Text vicGoldText, PlayerUIManager uiMgr, SerializedObject soUI)
    {
        if (vicPanel == null) return;
        StyleBackdrop(vicPanel, new Color(0.01f, 0.015f, 0.03f, 0.88f));

        Transform cardTr = vicPanel.transform.Find("Image");
        if (cardTr == null) return;
        GameObject card = cardTr.gameObject;
        RectTransform cRt = card.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.anchoredPosition = new Vector2(0f, -22f);
        cRt.sizeDelta = new Vector2(1000f, 610f);
        Image cImg = card.GetComponent<Image>();
        cImg.sprite = spVictoryPlate != null ? spVictoryPlate : spPanel;
        cImg.type = spVictoryPlate != null ? Image.Type.Simple : Image.Type.Sliced;
        cImg.color = Color.white;
        RemoveComponentIfExists<Outline>(card);

        Button btnMenu = cardTr.Find("Button")?.GetComponent<Button>();
        if (vicGoldText != null) vicGoldText.transform.SetParent(cardTr, false);
        if (btnMenu != null) btnMenu.transform.SetParent(cardTr, false);

        var keep = new HashSet<Transform>();
        if (vicGoldText != null) keep.Add(vicGoldText.transform);
        if (btnMenu != null) keep.Add(btnMenu.transform);
        for (int i = cardTr.childCount - 1; i >= 0; i--)
        {
            Transform ch = cardTr.GetChild(i);
            if (!keep.Contains(ch)) Object.DestroyImmediate(ch.gameObject);
        }

        // Overlapping top crest breaking above frame
        if (spVictory != null)
        {
            Image emb = CreateIcon("VictoryEmblem", cardTr, spVictory);
            emb.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            emb.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            emb.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            emb.rectTransform.anchoredPosition = new Vector2(0f, 18f);
            emb.rectTransform.sizeDelta = new Vector2(168f, 168f);
        }

        // Angled military ribbon banner
        GameObject ribbon = CreateIconObj("TitleBanner", cardTr, spRibbonBanner, new Color(0.76f, 0.50f, 0.08f, 1f));
        RectTransform rbRt = ribbon.GetComponent<RectTransform>();
        rbRt.anchorMin = new Vector2(0.5f, 1f);
        rbRt.anchorMax = new Vector2(0.5f, 1f);
        rbRt.pivot = new Vector2(0.5f, 1f);
        rbRt.anchoredPosition = new Vector2(0f, -78f);
        rbRt.sizeDelta = new Vector2(650f, 94f);

        TMP_Text title = CreateText("Title", ribbon.transform, "CHIẾN THẮNG!", 41, new Color(1f, 0.96f, 0.80f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        title.characterSpacing = 3f;
        Stretch(title.rectTransform, 44f, 4f, 44f, 4f);
        SetShadow(title.gameObject, 2.4f);

        TMP_Text sub = CreateText("Subtitle", cardTr, "KHU VỰC ĐÃ ĐƯỢC GIẢI PHÓNG", 16, new Color(0.32f, 0.90f, 0.54f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        sub.characterSpacing = 4.5f;
        AnchorTopStretch(sub.rectTransform, 60f, -182f, 28f);
        SetShadow(sub.gameObject, 1.4f);

        // 3-Column Stat Cards
        BuildStatCardRow(cardTr, -226f, "42", "02:15", "1,190",
            out TMP_Text kTxt, out TMP_Text tTxt, out TMP_Text sTxt);

        // Loot Reward Strip
        GameObject rewardPill = CreateSlicedBox("RewardBanner", cardTr, new Color(0.09f, 0.07f, 0.03f, 0.94f), spCard);
        rewardPill.GetComponent<Image>().raycastTarget = false;
        RectTransform rpRt = rewardPill.GetComponent<RectTransform>();
        rpRt.anchorMin = new Vector2(0.5f, 1f);
        rpRt.anchorMax = new Vector2(0.5f, 1f);
        rpRt.pivot = new Vector2(0.5f, 1f);
        rpRt.anchoredPosition = new Vector2(0f, -366f);
        rpRt.sizeDelta = new Vector2(540f, 64f);
        AddSideAccentBars(rewardPill.transform, ColGold, 5f);

        if (spCoin != null)
        {
            Image cIc = CreateIcon("Coin", rewardPill.transform, spCoin);
            cIc.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            cIc.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            cIc.rectTransform.pivot = new Vector2(0f, 0.5f);
            cIc.rectTransform.anchoredPosition = new Vector2(28f, 0f);
            cIc.rectTransform.sizeDelta = new Vector2(40f, 40f);
        }

        TMP_Text lootLbl = CreateText("LootLabel", rewardPill.transform, "CHIẾN LỢI PHẨM:", 17, new Color(0.84f, 0.76f, 0.52f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        lootLbl.characterSpacing = 1.5f;
        lootLbl.rectTransform.anchorMin = new Vector2(0f, 0f);
        lootLbl.rectTransform.anchorMax = new Vector2(0f, 1f);
        lootLbl.rectTransform.offsetMin = new Vector2(82f, 0f);
        lootLbl.rectTransform.offsetMax = new Vector2(290f, 0f);

        if (vicGoldText != null)
        {
            vicGoldText.transform.SetParent(rewardPill.transform, false);
            vicGoldText.transform.localScale = Vector3.one;
            vicGoldText.gameObject.name = "VictoryGoldText";
            ApplyFont(vicGoldText, 30, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
            vicGoldText.text = "+1,000 Vàng";
            vicGoldText.rectTransform.anchorMin = new Vector2(0f, 0f);
            vicGoldText.rectTransform.anchorMax = new Vector2(1f, 1f);
            vicGoldText.rectTransform.offsetMin = new Vector2(270f, 2f);
            vicGoldText.rectTransform.offsetMax = new Vector2(-28f, -2f);
            SetShadow(vicGoldText.gameObject, 1.5f);
        }

        // Sync status note
        TMP_Text statusTxt = CreateText("SyncNote", cardTr, "Đã ghi nhận điểm Bảng Xếp Hạng & tiến độ Nhiệm vụ ngày", 16, new Color(0.60f, 0.67f, 0.76f, 1f), TextAlignmentOptions.Center, FontStyles.Italic);
        AnchorBottomStretch(statusTxt.rectTransform, 60f, 118f, 28f);

        // Dual Action Buttons: CHƠI LẠI + VỀ CĂN CỨ
        Button btnReplay = CreateBottomModalButton("BtnReplay", cardTr, new Vector2(-162f, 68f), new Vector2(290f, 64f), new Color(0.09f, 0.50f, 0.25f, 1f), "CHƠI LẠI");
        UnityEventTools.AddPersistentListener(btnReplay.onClick, uiMgr.RestartLevel);
        StyleModalActionButton(btnMenu, new Vector2(162f, -237f), new Vector2(290f, 64f), new Color(0.76f, 0.47f, 0.05f, 1f), "VỀ CĂN CỨ");

        SetObj(soUI, "victoryKillsText", kTxt);
        SetObj(soUI, "victoryTimeText", tTxt);
        SetObj(soUI, "victoryScoreText", sTxt);
        SetObj(soUI, "victorySummaryText", statusTxt);

        vicPanel.SetActive(false);
    }

    private static void RebuildDefeatModal(GameObject defPanel, PlayerUIManager uiMgr, SerializedObject soUI)
    {
        if (defPanel == null) return;
        StyleBackdrop(defPanel, new Color(0.03f, 0.008f, 0.015f, 0.90f));

        Transform cardTr = defPanel.transform.Find("Image");
        if (cardTr == null) return;
        GameObject card = cardTr.gameObject;
        RectTransform cRt = card.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.anchoredPosition = new Vector2(0f, -22f);
        cRt.sizeDelta = new Vector2(1000f, 560f);
        Image cImg = card.GetComponent<Image>();
        cImg.sprite = spDefeatPlate != null ? spDefeatPlate : spPanel;
        cImg.type = spDefeatPlate != null ? Image.Type.Simple : Image.Type.Sliced;
        cImg.color = Color.white;
        RemoveComponentIfExists<Outline>(card);

        Button btnMenu = cardTr.Find("Button")?.GetComponent<Button>();
        if (btnMenu != null) btnMenu.transform.SetParent(cardTr, false);
        for (int i = cardTr.childCount - 1; i >= 0; i--)
        {
            Transform ch = cardTr.GetChild(i);
            if (btnMenu != null && ch == btnMenu.transform) continue;
            Object.DestroyImmediate(ch.gameObject);
        }

        // Overlapping top skull emblem
        if (spDefeat != null)
        {
            Image emb = CreateIcon("DefeatEmblem", cardTr, spDefeat);
            emb.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            emb.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            emb.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            emb.rectTransform.anchoredPosition = new Vector2(0f, 14f);
            emb.rectTransform.sizeDelta = new Vector2(150f, 150f);
        }

        // Angled blood-crimson ribbon banner
        GameObject ribbon = CreateIconObj("TitleBanner", cardTr, spRibbonBanner, new Color(0.58f, 0.09f, 0.12f, 1f));
        RectTransform rbRt = ribbon.GetComponent<RectTransform>();
        rbRt.anchorMin = new Vector2(0.5f, 1f);
        rbRt.anchorMax = new Vector2(0.5f, 1f);
        rbRt.pivot = new Vector2(0.5f, 1f);
        rbRt.anchoredPosition = new Vector2(0f, -78f);
        rbRt.sizeDelta = new Vector2(620f, 92f);

        TMP_Text title = CreateText("Title", ribbon.transform, "THẤT BẠI", 42, new Color(1f, 0.90f, 0.91f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        title.characterSpacing = 5f;
        Stretch(title.rectTransform, 44f, 4f, 44f, 4f);
        SetShadow(title.gameObject, 2.4f);

        TMP_Text sub = CreateText("Subtitle", cardTr, "CHIẾN BINH ĐÃ GỤC NGÃ TRÊN CHIẾN TRƯỜNG", 16, new Color(0.99f, 0.65f, 0.65f, 0.92f), TextAlignmentOptions.Center, FontStyles.Bold);
        sub.characterSpacing = 3.2f;
        AnchorTopStretch(sub.rectTransform, 60f, -182f, 28f);
        SetShadow(sub.gameObject, 1.4f);

        // 3-Column Stat Cards
        BuildStatCardRow(cardTr, -238f, "18", "01:04", "344",
            out TMP_Text kTxt, out TMP_Text tTxt, out TMP_Text sTxt);

        TMP_Text statusTxt = CreateText("SyncNote", cardTr, "Đã ghi nhận điểm Bảng Xếp Hạng & tiến độ Nhiệm vụ ngày", 16, new Color(0.72f, 0.62f, 0.65f, 1f), TextAlignmentOptions.Center, FontStyles.Italic);
        AnchorBottomStretch(statusTxt.rectTransform, 60f, 122f, 28f);

        // Dual Action Buttons: THỬ LẠI + VỀ CĂN CỨ
        Button btnRetry = CreateBottomModalButton("BtnRetry", cardTr, new Vector2(-162f, 70f), new Vector2(290f, 64f), new Color(0.76f, 0.47f, 0.05f, 1f), "THỬ LẠI");
        UnityEventTools.AddPersistentListener(btnRetry.onClick, uiMgr.RestartLevel);
        StyleModalActionButton(btnMenu, new Vector2(162f, -210f), new Vector2(290f, 64f), new Color(0.56f, 0.11f, 0.13f, 1f), "VỀ CĂN CỨ");

        SetObj(soUI, "defeatKillsText", kTxt);
        SetObj(soUI, "defeatTimeText", tTxt);
        SetObj(soUI, "defeatScoreText", sTxt);
        SetObj(soUI, "defeatSummaryText", statusTxt);

        defPanel.SetActive(false);
    }

    private static void BuildStatCardRow(Transform parent, float topY, string sampleKills, string sampleTime, string sampleScore,
        out TMP_Text killsOut, out TMP_Text timeOut, out TMP_Text scoreOut)
    {
        GameObject row = new GameObject("StatRow", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        RectTransform rr = row.GetComponent<RectTransform>();
        rr.anchorMin = new Vector2(0.5f, 1f);
        rr.anchorMax = new Vector2(0.5f, 1f);
        rr.pivot = new Vector2(0.5f, 1f);
        rr.anchoredPosition = new Vector2(0f, topY);
        rr.sizeDelta = new Vector2(860f, 114f);

        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 22f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        killsOut = CreateStatTile("StatKills", row.transform, "TIÊU DIỆT", sampleKills, new Color(0.94f, 0.27f, 0.27f, 1f), new Color(1f, 0.45f, 0.45f, 1f));
        timeOut  = CreateStatTile("StatTime",  row.transform, "SINH TỒN",  sampleTime,  new Color(0.22f, 0.74f, 0.97f, 1f), new Color(0.38f, 0.80f, 1f, 1f));
        scoreOut = CreateStatTile("StatScore", row.transform, "ĐIỂM BXH",  sampleScore, ColGold, ColGold);
    }

    private static TMP_Text CreateStatTile(string name, Transform parent, string label, string sampleVal, Color stripCol, Color valCol)
    {
        GameObject tile = new GameObject(name, typeof(RectTransform), typeof(Image));
        tile.transform.SetParent(parent, false);
        Image bg = tile.GetComponent<Image>();
        bg.color = new Color(0.03f, 0.045f, 0.07f, 0.92f);
        bg.raycastTarget = false;

        GameObject topStrip = new GameObject("TopStrip", typeof(RectTransform), typeof(Image));
        topStrip.transform.SetParent(tile.transform, false);
        Image sImg = topStrip.GetComponent<Image>();
        sImg.color = stripCol;
        sImg.raycastTarget = false;
        AnchorTopStretch(topStrip.GetComponent<RectTransform>(), 0f, 0f, 4f);

        TMP_Text lbl = CreateText("Label", tile.transform, label, 15, new Color(0.62f, 0.69f, 0.78f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        lbl.characterSpacing = 2.5f;
        AnchorTopStretch(lbl.rectTransform, 10f, -18f, 24f);

        TMP_Text val = CreateText("Value", tile.transform, sampleVal, 38, valCol, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorBottomStretch(val.rectTransform, 10f, 14f, 54f);
        SetShadow(val.gameObject, 1.8f);
        return val;
    }

    private static GameObject CreateIconObj(string name, Transform parent, Sprite sprite, Color tint)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Image img = obj.GetComponent<Image>();
        img.sprite = sprite;
        img.color = tint;
        img.preserveAspect = false;
        img.raycastTarget = false;
        return obj;
    }

    private static void AddSideAccentBars(Transform parent, Color color, float width)
    {
        foreach (bool left in new[] { true, false })
        {
            GameObject bar = new GameObject(left ? "LeftBar" : "RightBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(parent, false);
            Image img = bar.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            RectTransform rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(left ? 0f : 1f, 0f);
            rt.anchorMax = new Vector2(left ? 0f : 1f, 1f);
            rt.pivot = new Vector2(left ? 0f : 1f, 0.5f);
            rt.offsetMin = new Vector2(left ? 0f : -width, 8f);
            rt.offsetMax = new Vector2(left ? width : 0f, -8f);
        }
    }

    private static Button CreateBottomModalButton(string name, Transform parent, Vector2 bottomPos, Vector2 size, Color bgColor, string label)
    {
        GameObject obj = CreateSlicedBox(name, parent, bgColor, spBtn);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = bottomPos;
        rt.sizeDelta = size;

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        TMP_Text txt = CreateText("Label", obj.transform, label, 23, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 12f, 4f, 12f, 4f);
        SetShadow(txt.gameObject, 1.6f);
        return btn;
    }

    private static void RebuildSelectCardModal(LevelUpManager lvlMgr)
    {
        GameObject panel = lvlMgr.levelUpPanel;
        if (panel == null) return;
        StyleBackdrop(panel, new Color(0.01f, 0.015f, 0.025f, 0.88f));

        DestroyChildIfExists(panel.transform, "SelectHeader");
        GameObject header = new GameObject("SelectHeader", typeof(RectTransform));
        header.transform.SetParent(panel.transform, false);
        RectTransform hRt = header.GetComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0.5f, 0.5f);
        hRt.anchorMax = new Vector2(0.5f, 0.5f);
        hRt.anchoredPosition = new Vector2(0f, 344f);
        hRt.sizeDelta = new Vector2(960f, 108f);

        TMP_Text title = CreateText("Title", header.transform, "LÊN CẤP! CHỌN NÂNG CẤP", 40, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(title.rectTransform, 0f, 0f, 54f);
        SetShadow(title.gameObject, 2.2f);

        TMP_Text sub = CreateText("Subtitle", header.transform, "Nhấn vào thẻ hoặc bấm phím 1 / 2 / 3 để chọn nhanh", 20, ColMuted, TextAlignmentOptions.Center, FontStyles.Normal);
        AnchorBottomStretch(sub.rectTransform, 0f, 6f, 34f);

        // Assign new dark tactical card backgrounds to LevelUpManager
        SerializedObject soLvl = new SerializedObject(lvlMgr);
        SetObj(soLvl, "buffCardBackground", spCardBuff);
        SetObj(soLvl, "skillCardBackground", spCardSkill);
        soLvl.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(lvlMgr);

        float[] xs = { -462f, 0f, 462f };
        for (int i = 0; i < 3; i++)
        {
            if (lvlMgr.cardButtons == null || i >= lvlMgr.cardButtons.Length || lvlMgr.cardButtons[i] == null) continue;
            Button btn = lvlMgr.cardButtons[i];
            RectTransform cRt = btn.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.pivot = new Vector2(0.5f, 0.5f);
            cRt.anchoredPosition = new Vector2(xs[i], -34f);
            cRt.sizeDelta = new Vector2(416f, 558f);

            bool previewBuff = (i == 1);
            Image bg = btn.GetComponent<Image>();
            if (bg != null)
            {
                bg.sprite = previewBuff ? spCardBuff : spCardSkill;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            RemoveComponentIfExists<Outline>(btn.gameObject);

            Image iconRef = lvlMgr.cardIcons != null && i < lvlMgr.cardIcons.Length ? lvlMgr.cardIcons[i] : null;
            TMP_Text nameRef = lvlMgr.cardNames != null && i < lvlMgr.cardNames.Length ? lvlMgr.cardNames[i] : null;
            TMP_Text descRef = lvlMgr.cardDescriptions != null && i < lvlMgr.cardDescriptions.Length ? lvlMgr.cardDescriptions[i] : null;
            TMP_Text lvlRef  = lvlMgr.cardLevels != null && i < lvlMgr.cardLevels.Length ? lvlMgr.cardLevels[i] : null;

            var keep = new HashSet<Transform>();
            if (iconRef != null) { iconRef.transform.SetParent(btn.transform, false); keep.Add(iconRef.transform); }
            if (nameRef != null) { nameRef.transform.SetParent(btn.transform, false); keep.Add(nameRef.transform); }
            if (descRef != null) { descRef.transform.SetParent(btn.transform, false); keep.Add(descRef.transform); }
            if (lvlRef  != null) { lvlRef.transform.SetParent(btn.transform, false); keep.Add(lvlRef.transform); }

            for (int c = btn.transform.childCount - 1; c >= 0; c--)
            {
                Transform ch = btn.transform.GetChild(c);
                if (!keep.Contains(ch)) Object.DestroyImmediate(ch.gameObject);
            }

            // Top-left hotkey badge
            Color accent = previewBuff ? ColEmerald : ColGold;
            GameObject keyBadge = CreateSlicedBox("HotkeyBadge", btn.transform, ColCardInner, spCard);
            keyBadge.GetComponent<Image>().raycastTarget = false;
            RectTransform kbRt = keyBadge.GetComponent<RectTransform>();
            kbRt.anchorMin = new Vector2(0f, 1f);
            kbRt.anchorMax = new Vector2(0f, 1f);
            kbRt.pivot = new Vector2(0f, 1f);
            kbRt.anchoredPosition = new Vector2(22f, -22f);
            kbRt.sizeDelta = new Vector2(46f, 38f);
            SetOutline(keyBadge, accent, 1.3f);
            TMP_Text kTxt = CreateText("Key", keyBadge.transform, (i + 1).ToString(), 20, accent, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(kTxt.rectTransform, 0f, 0f, 0f, 0f);

            // Top-right level badge
            GameObject lvlBadge = CreateSlicedBox("LevelBadge", btn.transform, ColCardInner, spCard);
            lvlBadge.GetComponent<Image>().raycastTarget = false;
            RectTransform lbRt = lvlBadge.GetComponent<RectTransform>();
            lbRt.anchorMin = new Vector2(1f, 1f);
            lbRt.anchorMax = new Vector2(1f, 1f);
            lbRt.pivot = new Vector2(1f, 1f);
            lbRt.anchoredPosition = new Vector2(-22f, -22f);
            lbRt.sizeDelta = new Vector2(108f, 38f);
            SetOutline(lvlBadge, accent, 1.3f);
            if (lvlRef != null)
            {
                lvlRef.transform.SetParent(lvlBadge.transform, false);
                lvlRef.gameObject.name = "LevelText";
                ApplyFont(lvlRef, 19, accent, TextAlignmentOptions.Center, FontStyles.Bold);
                lvlRef.text = "MỚI!";
                Stretch(lvlRef.rectTransform, 6f, 2f, 6f, 2f);
            }

            // Icon showcase frame (no Outline on chamfered sliced sprite to avoid diagonal striping)
            GameObject iconBox = CreateSlicedBox("IconBox", btn.transform, previewBuff ? new Color(0.05f, 0.12f, 0.09f, 0.96f) : new Color(0.11f, 0.09f, 0.06f, 0.96f), spCard);
            iconBox.GetComponent<Image>().raycastTarget = false;
            RectTransform ibRt = iconBox.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0.5f, 1f);
            ibRt.anchorMax = new Vector2(0.5f, 1f);
            ibRt.pivot = new Vector2(0.5f, 1f);
            ibRt.anchoredPosition = new Vector2(0f, -84f);
            ibRt.sizeDelta = new Vector2(204f, 204f);
            RemoveComponentIfExists<Outline>(iconBox);

            if (iconRef != null)
            {
                iconRef.transform.SetParent(iconBox.transform, false);
                iconRef.transform.localScale = Vector3.one;
                iconRef.gameObject.name = "CardIcon";
                if (previewBuff && spHeart != null) iconRef.sprite = spHeart;
                else if (!previewBuff && spBoomExisting != null && i == 0) iconRef.sprite = spBoomExisting;
                else if (!previewBuff && spDashExisting != null && i == 2) iconRef.sprite = spDashExisting;
                iconRef.preserveAspect = true;
                iconRef.raycastTarget = false;
                Stretch(iconRef.rectTransform, 18f, 18f, 18f, 18f);
            }

            // Card Name
            if (nameRef != null)
            {
                nameRef.gameObject.name = "CardName";
                ApplyFont(nameRef, 27, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
                nameRef.enableAutoSizing = true;
                nameRef.fontSizeMin = 18;
                nameRef.fontSizeMax = 28;
                nameRef.text = previewBuff ? "Tăng Máu" : "Kỹ Năng Mới";
                AnchorTopStretch(nameRef.rectTransform, 24f, -308f, 44f);
                SetShadow(nameRef.gameObject, 1.5f);
            }

            // Description box
            GameObject descBox = CreateSlicedBox("DescBox", btn.transform, ColPanelDark, spCard);
            descBox.GetComponent<Image>().raycastTarget = false;
            RectTransform dbRt = descBox.GetComponent<RectTransform>();
            dbRt.anchorMin = new Vector2(0f, 0f);
            dbRt.anchorMax = new Vector2(1f, 0f);
            dbRt.pivot = new Vector2(0.5f, 0f);
            dbRt.offsetMin = new Vector2(22f, 24f);
            dbRt.offsetMax = new Vector2(-22f, 184f);
            SetOutline(descBox, new Color(0.28f, 0.34f, 0.44f, 0.65f), 1.1f);

            if (descRef != null)
            {
                descRef.transform.SetParent(descBox.transform, false);
                descRef.gameObject.name = "CardDesc";
                ApplyFont(descRef, 19, new Color(0.85f, 0.89f, 0.94f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
                descRef.enableAutoSizing = true;
                descRef.fontSizeMin = 14;
                descRef.fontSizeMax = 21;
                descRef.textWrappingMode = TextWrappingModes.Normal;
                descRef.text = "Tăng cường sức mạnh chiến đấu cho chiến binh.";
                Stretch(descRef.rectTransform, 14f, 10f, 14f, 10f);
            }
        }

        panel.SetActive(false);
    }

    // =========================================================================
    // HELPERS
    // =========================================================================
    private static void StyleSliderRow(Transform parent, Slider slider, string labelText, float topY, Color fillColor)
    {
        GameObject row = CreateSlicedBox("Row_" + labelText, parent, ColCardInner, spCard);
        row.GetComponent<Image>().raycastTarget = false;
        AnchorTopStretch(row.GetComponent<RectTransform>(), 34f, topY, 76f);
        SetOutline(row, ColBorder, 1.2f);

        TMP_Text lbl = CreateText("Label", row.transform, labelText, 21, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
        lbl.rectTransform.anchorMax = new Vector2(0f, 1f);
        lbl.rectTransform.pivot = new Vector2(0f, 0.5f);
        lbl.rectTransform.offsetMin = new Vector2(22f, 0f);
        lbl.rectTransform.offsetMax = new Vector2(256f, 0f);

        if (slider == null) return;
        slider.transform.SetParent(row.transform, false);
        RectTransform sRt = slider.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 0.5f);
        sRt.anchorMax = new Vector2(1f, 0.5f);
        sRt.pivot = new Vector2(0.5f, 0.5f);
        sRt.offsetMin = new Vector2(262f, -18f);
        sRt.offsetMax = new Vector2(-24f, 18f);

        Transform bgTr = slider.transform.Find("Background");
        if (bgTr != null)
        {
            Image bgImg = bgTr.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = spBar;
                bgImg.type = Image.Type.Sliced;
                bgImg.color = ColTrack;
            }
            SetOutline(bgTr.gameObject, new Color(0.32f, 0.38f, 0.48f, 0.85f), 1.1f);
        }

        if (slider.fillRect != null)
        {
            Image fImg = slider.fillRect.GetComponent<Image>();
            if (fImg != null)
            {
                fImg.sprite = spBar;
                fImg.type = Image.Type.Sliced;
                fImg.color = fillColor;
            }
        }

        if (slider.handleRect != null)
        {
            slider.handleRect.sizeDelta = new Vector2(36f, 0f);
            Image hImg = slider.handleRect.GetComponent<Image>();
            if (hImg != null)
            {
                hImg.sprite = spSliderKnob;
                hImg.type = Image.Type.Simple;
                hImg.preserveAspect = true;
                hImg.color = Color.white;
            }
        }
        slider.value = 0.8f;
    }

    private static void StyleModalActionButton(Button btn, Vector2 pos, Vector2 size, Color bgColor, string label)
    {
        if (btn == null) return;
        RectTransform rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = btn.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = spBtn;
            img.type = Image.Type.Sliced;
            img.color = bgColor;
        }
        SetOutline(btn.gameObject, new Color(1f, 1f, 1f, 0.22f), 1.2f);
        ClearChildrenImmediate(btn.transform);

        TMP_Text txt = CreateText("Label", btn.transform, label, 23, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 12f, 4f, 12f, 4f);
        SetShadow(txt.gameObject, 1.6f);
    }

    private static TMP_Text CreateSummaryStrip(Transform parent, float bottomY, Color outlineCol)
    {
        GameObject strip = CreateSlicedBox("AwsMatchSummary", parent, ColCardInner, spCard);
        strip.GetComponent<Image>().raycastTarget = false;
        RectTransform rt = strip.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, bottomY);
        rt.sizeDelta = new Vector2(860f, 80f);
        SetOutline(strip, new Color(outlineCol.r, outlineCol.g, outlineCol.b, 0.72f), 1.4f);

        TMP_Text txt = CreateText("SummaryText", strip.transform,
            "Tiêu diệt: <color=#FF6B6B>42</color>   •   Sinh tồn: <color=#5CC2FF>02:15</color>   •   Điểm BXH: <color=#F5B82E>1,190</color>\n<size=80%><color=#9AA5B4>Đã ghi nhận điểm Bảng Xếp Hạng & tiến độ Nhiệm vụ ngày</color></size>",
            20, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 18f, 6f, 18f, 6f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 13;
        txt.fontSizeMax = 21;
        return txt;
    }

    private static void StyleBackdrop(GameObject obj, Color color)
    {
        Stretch(obj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        Image img = obj.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.type = Image.Type.Simple;
            img.color = color;
        }
    }

    private static void AddTopAccentLine(Transform parent, Color color, float marginX)
    {
        GameObject line = new GameObject("TopAccent", typeof(RectTransform), typeof(Image));
        line.transform.SetParent(parent, false);
        Image img = line.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -6f);
        rt.sizeDelta = new Vector2(-marginX * 2f, 4f);
    }

    private static void EnsurePopupSiblingOrder(Transform root)
    {
        string[] order = {
            "TakeDame", "BossWarningOverlay", "MatchStatsHUD",
            "Panel", "PanelSetting", "SelectCard", "PanelVictory", "PanelDefeat"
        };
        foreach (string n in order)
        {
            Transform tr = root.Find(n);
            if (tr != null) tr.SetAsLastSibling();
        }
    }

    private static void LoadAssets()
    {
        spPanel         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_panel_frame.png");
        spCard          = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_card_frame.png");
        spBtn           = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_btn_frame.png");
        spBar           = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_bar_frame.png");
        spCircleBtn     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_circle_btn.png");
        spAccentRing    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_accent_ring.png");
        spCooldownMask  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_cooldown_mask.png");
        spJoyRing       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_joystick_ring.png");
        spJoyKnob       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_joystick_knob.png");
        spBloodVignette = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_blood_vignette.png");
        spCardBuff      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_card_buff_frame.png");
        spCardSkill     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_card_skill_frame.png");
        spSliderKnob    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_slider_knob.png");
        spVictoryPlate  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_victory_plate.png");
        spDefeatPlate   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_defeat_plate.png");
        spRibbonBanner  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_ribbon_banner.png");

        spHeart         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_heart.png");
        spAmmo          = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_ammo.png");
        spSettings      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_settings.png");
        spSwitch        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_switch.png");
        spVictory       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_victory.png");
        spDefeat        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_defeat.png");
        spBossAlert     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/hud_icon_boss_alert.png");
        spLeaderboard   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_leaderboard.png");
        spCoin          = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_gold_coin.png");

        spBoomExisting  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/image-removebg-preview (6).png");
        spDashExisting  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/image-removebg-preview (7).png");

        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    }

    private static GameObject CreateSlicedBox(string name, Transform parent, Color color, Sprite sprite)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Image img = obj.GetComponent<Image>();
        img.color = color;
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        return obj;
    }

    private static Image CreateIcon(string name, Transform parent, Sprite sprite)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Image img = obj.GetComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    private static TMP_Text CreateText(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align, FontStyles style)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        ApplyFont(tmp, size, color, align, style);
        tmp.text = text;
        return tmp;
    }

    private static void ApplyFont(TMP_Text tmp, float size, Color color, TextAlignmentOptions align, FontStyles style)
    {
        if (font != null) tmp.font = font;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
    }

    private static void SetOutline(GameObject obj, Color color, float dist)
    {
        Outline ol = obj.GetComponent<Outline>() ?? obj.AddComponent<Outline>();
        ol.effectColor = color;
        ol.effectDistance = new Vector2(dist, -dist);
    }

    private static void SetShadow(GameObject obj, float dist)
    {
        Shadow sh = obj.GetComponent<Shadow>() ?? obj.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.85f);
        sh.effectDistance = new Vector2(dist, -dist);
    }

    private static void RemoveComponentIfExists<T>(GameObject obj) where T : Component
    {
        T c = obj.GetComponent<T>();
        if (c != null) Object.DestroyImmediate(c);
    }

    private static void DestroyChildIfExists(Transform parent, string name)
    {
        Transform ch = parent.Find(name);
        if (ch != null) Object.DestroyImmediate(ch.gameObject);
    }

    private static void ClearChildrenImmediate(Transform parent, Transform keep = null)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform ch = parent.GetChild(i);
            if (keep != null && ch == keep) continue;
            Object.DestroyImmediate(ch.gameObject);
        }
    }

    private static void Stretch(RectTransform rt, float left, float bottom, float right, float top)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void AnchorTopStretch(RectTransform rt, float marginX, float topY, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(marginX, topY - height);
        rt.offsetMax = new Vector2(-marginX, topY);
    }

    private static void AnchorBottomStretch(RectTransform rt, float marginX, float bottomY, float height)
    {
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.offsetMin = new Vector2(marginX, bottomY);
        rt.offsetMax = new Vector2(-marginX, bottomY + height);
    }

    private static void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform ch in obj.transform)
            SetLayerRecursively(ch.gameObject, layer);
    }

    private static T GetObj<T>(SerializedObject so, string propName) where T : Object
    {
        SerializedProperty p = so.FindProperty(propName);
        return p != null ? p.objectReferenceValue as T : null;
    }

    private static void SetObj(SerializedObject so, string propName, Object val)
    {
        SerializedProperty p = so.FindProperty(propName);
        if (p != null) p.objectReferenceValue = val;
    }

    private struct WallSnapshot
    {
        public string targetName;
        public int layer;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public Sprite sprite;
        public Material material;
        public Color color;
        public SpriteDrawMode drawMode;
        public Vector2 spriteSize;
        public bool flipX;
        public bool flipY;
        public int sortingLayerID;
        public int sortingOrder;
        public SpriteTileMode tileMode;
        public Vector2 colliderSize;
        public Vector2 colliderOffset;
        public bool isTrigger;
    }

    private struct ConfinerSnapshot
    {
        public bool valid;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public Vector2 offset;
        public List<Vector2[]> paths;
    }

    [MenuItem("Tools/Zombie Slayer/Apply Mobile UI & Map Fixes")]
    public static void ApplyMobileAndMapFixes()
    {
        // 1. Disable InfiniteObjectSpawn prefab
        string spawnerPrefabPath = "Assets/Prefabs/Cần thiết/InfiniteObjectSpawn.prefab";
        if (File.Exists(spawnerPrefabPath))
        {
            GameObject spRoot = PrefabUtility.LoadPrefabContents(spawnerPrefabPath);
            try
            {
                DisableAllSpawners(spRoot);
                spRoot.SetActive(false);
                PrefabUtility.SaveAsPrefabAsset(spRoot, spawnerPrefabPath);
                Debug.Log($"[MobileAndMapFixes] Disabled spawner prefab: {spawnerPrefabPath}");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(spRoot);
            }
        }

        // 2. Add MobileGameplayUIScaler and disable nested InfiniteObjectSpawn in Canvas.prefab
        string canvasPrefabPath = AssetDatabase.GUIDToAssetPath(CanvasPrefabGuid);
        if (string.IsNullOrEmpty(canvasPrefabPath) || !File.Exists(canvasPrefabPath))
            canvasPrefabPath = "Assets/Prefabs/Cần thiết/Canvas.prefab";

        if (File.Exists(canvasPrefabPath))
        {
            GameObject canvasRoot = PrefabUtility.LoadPrefabContents(canvasPrefabPath);
            try
            {
                if (canvasRoot.GetComponent<MobileGameplayUIScaler>() == null)
                {
                    canvasRoot.AddComponent<MobileGameplayUIScaler>();
                    Debug.Log("[MobileAndMapFixes] Added MobileGameplayUIScaler to Canvas.prefab");
                }
                DisableAllSpawners(canvasRoot);
                PrefabUtility.SaveAsPrefabAsset(canvasRoot, canvasPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(canvasRoot);
            }
        }
        else
        {
            Debug.LogError($"[MobileAndMapFixes] Canvas.prefab not found at {canvasPrefabPath}");
        }

        // 3. Extract walls & confiner from Level3.unity and make Level3 infinite looping
        var wallSnapshots = new List<WallSnapshot>();
        var confinerSnapshot = new ConfinerSnapshot { valid = false, paths = new List<Vector2[]>() };

        var wallNameMap = new Dictionary<string, string>
        {
            { "GameObject",     "ArenaWall_Left" },
            { "GameObject (1)", "ArenaWall_Top" },
            { "GameObject (2)", "ArenaWall_Right" },
            { "GameObject (3)", "ArenaWall_Bottom" }
        };

        string level3Path = "Assets/Scenes/Level3.unity";
        Scene s3 = EditorSceneManager.OpenScene(level3Path, OpenSceneMode.Single);
        var toDestroyInL3 = new List<GameObject>();

        foreach (GameObject go in s3.GetRootGameObjects())
        {
            if (wallNameMap.TryGetValue(go.name, out string newWallName))
            {
                BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (bc != null && sr != null)
                {
                    wallSnapshots.Add(new WallSnapshot
                    {
                        targetName = newWallName,
                        layer = go.layer,
                        position = go.transform.position,
                        rotation = go.transform.rotation,
                        scale = go.transform.localScale,
                        sprite = sr.sprite,
                        material = sr.sharedMaterial,
                        color = sr.color,
                        drawMode = sr.drawMode,
                        spriteSize = sr.size,
                        flipX = sr.flipX,
                        flipY = sr.flipY,
                        sortingLayerID = sr.sortingLayerID,
                        sortingOrder = sr.sortingOrder,
                        tileMode = sr.tileMode,
                        colliderSize = bc.size,
                        colliderOffset = bc.offset,
                        isTrigger = bc.isTrigger
                    });
                    toDestroyInL3.Add(go);
                }
            }
            else if (go.name == "GameObject (4)")
            {
                PolygonCollider2D poly = go.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    confinerSnapshot.valid = true;
                    confinerSnapshot.position = go.transform.position;
                    confinerSnapshot.rotation = go.transform.rotation;
                    confinerSnapshot.scale = go.transform.localScale;
                    confinerSnapshot.offset = poly.offset;
                    confinerSnapshot.paths = new List<Vector2[]>();
                    for (int i = 0; i < poly.pathCount; i++)
                        confinerSnapshot.paths.Add(poly.GetPath(i));
                    toDestroyInL3.Add(go);
                }
            }
        }

        foreach (GameObject go in toDestroyInL3)
        {
            Debug.Log($"[MobileAndMapFixes] Removing {go.name} from Level3.unity");
            Object.DestroyImmediate(go);
        }

        // Clear confiner in Level3 and ensure infinite background + no spawners
        SetSceneConfiner(s3, null, 0.1f);
        EnsureInfiniteBackgroundEnabled(s3);
        DisableAllSpawnersInScene(s3);
        EditorSceneManager.MarkSceneDirty(s3);
        EditorSceneManager.SaveScene(s3);
        Debug.Log($"[MobileAndMapFixes] Level3.unity updated (removed {toDestroyInL3.Count} boundary objects, confiner cleared, InfiniteBackground enabled).");

        // 4. Recreate walls & confiner in Level2.unity (Map 2 = bounded)
        string level2Path = "Assets/Scenes/Level2.unity";
        Scene s2 = EditorSceneManager.OpenScene(level2Path, OpenSceneMode.Single);

        if (wallSnapshots.Count > 0 || confinerSnapshot.valid)
        {
            // Clean previous copies if re-run
            foreach (GameObject go in s2.GetRootGameObjects())
            {
                if (go.name.StartsWith("ArenaWall_") || go.name == "ArenaConfiner")
                    Object.DestroyImmediate(go);
            }

            foreach (WallSnapshot ws in wallSnapshots)
            {
                GameObject wall = new GameObject(ws.targetName);
                wall.layer = ws.layer;
                wall.transform.position = ws.position;
                wall.transform.rotation = ws.rotation;
                wall.transform.localScale = ws.scale;

                SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
                sr.sprite = ws.sprite;
                sr.sharedMaterial = ws.material;
                sr.color = ws.color;
                sr.drawMode = ws.drawMode;
                sr.size = ws.spriteSize;
                sr.flipX = ws.flipX;
                sr.flipY = ws.flipY;
                sr.sortingLayerID = ws.sortingLayerID;
                sr.sortingOrder = ws.sortingOrder;
                sr.tileMode = ws.tileMode;

                BoxCollider2D bc = wall.AddComponent<BoxCollider2D>();
                bc.offset = ws.colliderOffset;
                bc.size = ws.colliderSize;
                bc.isTrigger = ws.isTrigger;
            }

            PolygonCollider2D newConfinerPoly = null;
            if (confinerSnapshot.valid)
            {
                GameObject confinerGo = new GameObject("ArenaConfiner");
                confinerGo.layer = 0;
                confinerGo.transform.position = confinerSnapshot.position;
                confinerGo.transform.rotation = confinerSnapshot.rotation;
                confinerGo.transform.localScale = confinerSnapshot.scale;

                newConfinerPoly = confinerGo.AddComponent<PolygonCollider2D>();
                newConfinerPoly.isTrigger = true;
                newConfinerPoly.offset = confinerSnapshot.offset;
                newConfinerPoly.pathCount = confinerSnapshot.paths.Count;
                for (int i = 0; i < confinerSnapshot.paths.Count; i++)
                    newConfinerPoly.SetPath(i, confinerSnapshot.paths[i]);
            }

            SetSceneConfiner(s2, newConfinerPoly, 0.1f);
            Debug.Log($"[MobileAndMapFixes] Level2.unity received {wallSnapshots.Count} walls and confiner={newConfinerPoly != null}.");
        }
        else
        {
            Debug.LogWarning("[MobileAndMapFixes] No boundary objects found in Level3.unity to move (maybe already moved?).");
        }

        DisableAllSpawnersInScene(s2);
        EditorSceneManager.MarkSceneDirty(s2);
        EditorSceneManager.SaveScene(s2);

        // 5. Ensure Level1.unity has InfiniteBackground enabled and no spawners
        string level1Path = "Assets/Scenes/Level1.unity";
        Scene s1 = EditorSceneManager.OpenScene(level1Path, OpenSceneMode.Single);
        EnsureInfiniteBackgroundEnabled(s1);
        DisableAllSpawnersInScene(s1);
        EditorSceneManager.MarkSceneDirty(s1);
        EditorSceneManager.SaveScene(s1);

        // 6. Bump product version to 1.5
        PlayerSettings.bundleVersion = "1.5";
        AssetDatabase.SaveAssets();
        Debug.Log("[MobileAndMapFixes] DONE! PlayerSettings.bundleVersion = 1.5");
    }

    private static void DisableAllSpawners(GameObject root)
    {
        if (root == null) return;
        foreach (InfiniteObstacleSpawner sp in root.GetComponentsInChildren<InfiniteObstacleSpawner>(true))
        {
            SerializedObject so = new SerializedObject(sp);
            SerializedProperty enProp = so.FindProperty("spawningEnabled");
            if (enProp != null) enProp.boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            sp.enabled = false;
            sp.gameObject.SetActive(false);
        }
        foreach (Transform tr in root.GetComponentsInChildren<Transform>(true))
        {
            if (tr.name == "InfiniteObjectSpawn")
                tr.gameObject.SetActive(false);
        }
    }

    private static void DisableAllSpawnersInScene(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            DisableAllSpawners(root);
        }
    }

    private static void EnsureInfiniteBackgroundEnabled(Scene scene)
    {
        int count = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (InfiniteBackground bg in root.GetComponentsInChildren<InfiniteBackground>(true))
            {
                bg.gameObject.SetActive(true);
                bg.enabled = true;
                count++;
            }
        }
        Debug.Log($"[MobileAndMapFixes] Ensured {count} InfiniteBackground(s) enabled in {scene.name}.");
    }

    private static void SetSceneConfiner(Scene scene, Collider2D boundingShape, float damping)
    {
        int updated = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (MonoBehaviour mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                string typeName = mb.GetType().Name;
                if (!typeName.Contains("CinemachineConfiner")) continue;

                SerializedObject so = new SerializedObject(mb);
                SerializedProperty shapeProp = so.FindProperty("m_BoundingShape2D");
                SerializedProperty dampProp = so.FindProperty("m_Damping");
                if (shapeProp != null)
                {
                    shapeProp.objectReferenceValue = boundingShape;
                }
                if (dampProp != null)
                {
                    dampProp.floatValue = damping;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(mb);
                updated++;
                Debug.Log($"[MobileAndMapFixes] Updated {typeName} on {mb.gameObject.name} in {scene.name}: m_BoundingShape2D={(boundingShape != null ? boundingShape.name : "null")}");
            }
        }
        if (updated == 0)
            Debug.LogWarning($"[MobileAndMapFixes] No CinemachineConfiner found in {scene.name}!");
    }
}
