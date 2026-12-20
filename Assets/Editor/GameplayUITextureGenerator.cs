using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class GameplayUITextureGenerator
{
    private const string OutputDir = "Assets/Resources/UI";

    [MenuItem("Tools/Zombie Slayer/Generate Procedural Gameplay UI Sprites")]
    public static void GenerateProceduralGameplaySprites()
    {
        EnsureDir(OutputDir);

        SavePng("hud_circle_btn.png", GenerateCircleButton(256));
        SavePng("hud_cooldown_mask.png", GenerateCooldownMask(256));
        SavePng("hud_joystick_ring.png", GenerateJoystickRing(256));
        SavePng("hud_joystick_knob.png", GenerateJoystickKnob(128));
        SavePng("hud_blood_vignette.png", GenerateBloodVignette(512));
        SavePng("hud_card_buff_frame.png", GenerateCardFrame(256, 340,
            fillTop: Hex("#101A17"),
            fillBot: Hex("#0A100F"),
            border: Hex("#22C55E"),
            innerBorder: new Color(0.13f, 0.77f, 0.37f, 0.35f),
            accent: Hex("#4ADE80")));
        SavePng("hud_card_skill_frame.png", GenerateCardFrame(256, 340,
            fillTop: Hex("#1A1314"),
            fillBot: Hex("#0F0C10"),
            border: Hex("#F59E0B"),
            innerBorder: new Color(0.96f, 0.62f, 0.04f, 0.38f),
            accent: Hex("#FBBF24")));
        SavePng("hud_slider_knob.png", GenerateSliderKnob(64));
        SavePng("hud_accent_ring.png", GenerateAccentRing(256));
        SavePng("hud_icon_settings.png", GenerateSettingsGearIcon(256));
        SavePng("hud_icon_switch.png", GenerateSwitchWeaponIcon(256));
        SavePng("hud_icon_heart.png", GenerateHeartIcon(256));
        SavePng("hud_icon_ammo.png", GenerateAmmoIcon(256));
        SavePng("hud_icon_boss_alert.png", GenerateBossAlertIcon(256));
        SavePng("hud_icon_defeat.png", GenerateDefeatSkullIcon(256));
        SavePng("hud_victory_plate.png", GenerateBattleDossierPlate(1024, 640, isVictory: true));
        SavePng("hud_defeat_plate.png", GenerateBattleDossierPlate(1024, 640, isVictory: false));
        SavePng("hud_ribbon_banner.png", GenerateRibbonBanner(680, 110));

        AssetDatabase.Refresh();
        Debug.Log("[GameplayUITextureGenerator] Generated 18 procedural gameplay UI sprites in Assets/Resources/UI/");
    }

    public static int ProcessVictoryIcon()
    {
        var map = new Dictionary<string, string>
        {
            { "hud_icon_victory.png", @"C:\Users\HP\.gemini\antigravity\brain\0cbcede1-d3ca-43b6-9bb7-415fefb62669\victory_emblem_1797700952468.jpg" }
        };
        return ProcessGeneratedGameplayIcons(map);
    }

    public static int ProcessGeneratedGameplayIcons(Dictionary<string, string> destNameToSrcPath)
    {
        EnsureDir(OutputDir);
        int processed = 0;

        foreach (var kv in destNameToSrcPath)
        {
            string destName = kv.Key;
            string srcPath = kv.Value;
            if (string.IsNullOrEmpty(srcPath) || !File.Exists(srcPath))
            {
                Debug.LogWarning($"[GameplayUITextureGenerator] Source missing for {destName}: {srcPath}");
                continue;
            }

            byte[] raw = File.ReadAllBytes(srcPath);
            Texture2D src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!src.LoadImage(raw))
            {
                Debug.LogWarning($"[GameplayUITextureGenerator] Failed to decode image: {srcPath}");
                Object.DestroyImmediate(src);
                continue;
            }

            Texture2D cleaned = RemoveBlackBackgroundFloodFill(src, 256, hardThreshold: 26, softThreshold: 56, padPx: 14);
            SavePng(destName, cleaned);

            Object.DestroyImmediate(src);
            Object.DestroyImmediate(cleaned);
            processed++;
        }

        AssetDatabase.Refresh();
        Debug.Log($"[GameplayUITextureGenerator] Processed {processed}/{destNameToSrcPath.Count} generated HUD icons.");
        return processed;
    }

    // =========================================================================
    // BORDER FLOOD-FILL BLACK BACKGROUND REMOVAL + CENTERED 256x256 RESIZE
    // =========================================================================
    private static Texture2D RemoveBlackBackgroundFloodFill(Texture2D src, int targetSize, int hardThreshold, int softThreshold, int padPx)
    {
        int w = src.width;
        int h = src.height;
        Color32[] pixels = src.GetPixels32();
        bool[] bgVisited = new bool[w * h];
        Queue<int> q = new Queue<int>();

        // Enqueue border pixels that are dark enough to be background
        for (int x = 0; x < w; x++)
        {
            TryEnqueue(x, 0, w, h, pixels, bgVisited, q, softThreshold);
            TryEnqueue(x, h - 1, w, h, pixels, bgVisited, q, softThreshold);
        }
        for (int y = 1; y < h - 1; y++)
        {
            TryEnqueue(0, y, w, h, pixels, bgVisited, q, softThreshold);
            TryEnqueue(w - 1, y, w, h, pixels, bgVisited, q, softThreshold);
        }

        // Flood fill connected near-black region from outer border only
        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };
        while (q.Count > 0)
        {
            int idx = q.Dequeue();
            int px = idx % w;
            int py = idx / w;
            for (int d = 0; d < 4; d++)
            {
                int nx = px + dx[d];
                int ny = py + dy[d];
                if (nx >= 0 && nx < w && ny >= 0 && ny < h)
                    TryEnqueue(nx, ny, w, h, pixels, bgVisited, q, softThreshold);
            }
        }

        // Also clear isolated pure-black interior holes only if connected to very dark pixels (< 14)? No, keep dark gunmetal opaque!
        // Apply alpha: border-connected dark pixels become transparent or smoothly feathered
        int minX = w, maxX = 0, minY = h, maxY = 0;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int idx = y * w + x;
                Color32 c = pixels[idx];
                if (bgVisited[idx])
                {
                    int maxRgb = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
                    if (maxRgb <= hardThreshold)
                    {
                        c.a = 0;
                    }
                    else
                    {
                        float t = Mathf.InverseLerp(hardThreshold, softThreshold, maxRgb);
                        // Smooth edge feathering so anti-aliased silhouettes don't halo
                        c.a = (byte)Mathf.RoundToInt(Mathf.SmoothStep(0f, 1f, t) * 255f);
                        // Premultiplied un-bleed slight brightening isn't needed for dark edges, leave RGB intact
                    }
                    pixels[idx] = c;
                }
                else
                {
                    // Softly feather pixels directly adjacent to removed bg if dark
                    int maxRgb = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
                    if (maxRgb < softThreshold + 18)
                    {
                        bool touchesBg = (x > 0 && bgVisited[idx - 1]) || (x < w - 1 && bgVisited[idx + 1]) ||
                                         (y > 0 && bgVisited[idx - w]) || (y < h - 1 && bgVisited[idx + w]);
                        if (touchesBg)
                        {
                            float t = Mathf.InverseLerp(hardThreshold, softThreshold + 18, maxRgb);
                            c.a = (byte)Mathf.RoundToInt(Mathf.Lerp(0.35f, 1f, t) * 255f);
                            pixels[idx] = c;
                        }
                    }
                }

                if (pixels[idx].a > 16)
                {
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }
        }

        if (maxX <= minX || maxY <= minY)
        {
            minX = 0; maxX = w - 1; minY = 0; maxY = h - 1;
        }

        Texture2D keyed = new Texture2D(w, h, TextureFormat.RGBA32, false);
        keyed.SetPixels32(pixels);
        keyed.Apply();

        // Crop bounding box & fit centered into targetSize x targetSize with padding
        int cw = maxX - minX + 1;
        int ch = maxY - minY + 1;
        float avail = targetSize - padPx * 2f;
        float scale = Mathf.Min(avail / cw, avail / ch);
        int drawW = Mathf.Max(1, Mathf.RoundToInt(cw * scale));
        int drawH = Mathf.Max(1, Mathf.RoundToInt(ch * scale));
        int offX = (targetSize - drawW) / 2;
        int offY = (targetSize - drawH) / 2;

        Texture2D dst = new Texture2D(targetSize, targetSize, TextureFormat.RGBA32, false);
        Color32[] clear = new Color32[targetSize * targetSize];
        dst.SetPixels32(clear);

        for (int dyIdx = 0; dyIdx < drawH; dyIdx++)
        {
            float v = (dyIdx + 0.5f) / drawH;
            float sy = minY + v * (ch - 1);
            for (int dxIdx = 0; dxIdx < drawW; dxIdx++)
            {
                float u = (dxIdx + 0.5f) / drawW;
                float sx = minX + u * (cw - 1);
                Color col = keyed.GetPixelBilinear(sx / (w - 1f), sy / (h - 1f));
                dst.SetPixel(offX + dxIdx, offY + dyIdx, col);
            }
        }
        dst.Apply();
        Object.DestroyImmediate(keyed);
        return dst;
    }

    private static void TryEnqueue(int x, int y, int w, int h, Color32[] pixels, bool[] visited, Queue<int> q, int softThreshold)
    {
        int idx = y * w + x;
        if (visited[idx]) return;
        Color32 c = pixels[idx];
        int maxRgb = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
        if (maxRgb <= softThreshold)
        {
            visited[idx] = true;
            q.Enqueue(idx);
        }
    }

    // =========================================================================
    // PROCEDURAL SPRITE GENERATORS
    // =========================================================================
    private static Texture2D GenerateCircleButton(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rOuter = size * 0.485f;
        float rRingIn = size * 0.435f;
        float rBevelIn = size * 0.405f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(rOuter + 1.2f - d);
                if (alpha <= 0.001f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float ny = (y - c) / rOuter; // +1 top, -1 bottom
                Color col;
                if (d > rRingIn)
                {
                    // Outer dark steel rim with subtle top sheen
                    Color rimBase = Hex("#4B596E");
                    Color rimDark = Hex("#1F2632");
                    col = Color.Lerp(rimDark, rimBase, Mathf.Clamp01(ny * 0.5f + 0.65f));
                }
                else if (d > rBevelIn)
                {
                    // Recessed dark groove
                    col = Hex("#0B0F16");
                }
                else
                {
                    // Gunmetal radial interior gradient
                    float rn = d / rBevelIn;
                    Color center = Hex("#1D2634");
                    Color edge = Hex("#10151E");
                    col = Color.Lerp(center, edge, rn * rn);
                    // Subtle top specular highlight crescent
                    float spec = Mathf.Clamp01((ny - 0.15f) * 1.1f) * (1f - rn * 0.65f);
                    col = Color.Lerp(col, new Color(0.55f, 0.65f, 0.80f, 1f), spec * 0.18f);
                }

                col.a = alpha;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateCooldownMask(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float r = size * 0.485f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                float a = Mathf.Clamp01(r + 1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateJoystickRing(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rOuter = size * 0.485f;
        float rOuterIn = size * 0.455f;
        float rInnerOut = size * 0.31f;
        float rInnerIn = size * 0.295f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > rOuter + 1.5f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float aa = Mathf.Clamp01(rOuter + 1.2f - d);
                Color col = new Color(0.043f, 0.059f, 0.086f, 0.48f * aa); // #0B0F16 @ 48%

                // Outer metallic ring
                if (d >= rOuterIn - 1f)
                {
                    float ringBlend = Mathf.Clamp01(d - (rOuterIn - 1f));
                    Color ringCol = Hex("#6B7A90");
                    ringCol.a = 0.92f * aa;
                    col = Color.Lerp(col, ringCol, ringBlend);
                }
                // Inner radar ring
                if (d >= rInnerIn && d <= rInnerOut)
                {
                    Color innerCol = new Color(0.32f, 0.39f, 0.49f, 0.55f);
                    col = Blend(col, innerCol);
                }
                // Subtle cardinal reticle ticks at N/S/E/W
                bool onCrossH = Mathf.Abs(dy) < 2.2f && d > rInnerOut * 0.65f && d < rOuterIn * 0.94f;
                bool onCrossV = Mathf.Abs(dx) < 2.2f && d > rInnerOut * 0.65f && d < rOuterIn * 0.94f;
                if (onCrossH || onCrossV)
                {
                    col = Blend(col, new Color(0.58f, 0.67f, 0.78f, 0.25f));
                }

                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateJoystickKnob(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rOuter = size * 0.47f;
        float rRimIn = size * 0.40f;
        float rAmberOut = size * 0.25f;
        float rAmberIn = size * 0.20f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(rOuter + 1.2f - d);
                if (alpha <= 0.001f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float ny = dy / rOuter;
                Color col;
                if (d > rRimIn)
                {
                    col = Color.Lerp(Hex("#2A3444"), Hex("#718198"), Mathf.Clamp01(ny * 0.5f + 0.6f));
                }
                else
                {
                    float rn = d / rRimIn;
                    col = Color.Lerp(Hex("#293446"), Hex("#141A24"), rn * rn);
                    if (d >= rAmberIn && d <= rAmberOut)
                    {
                        col = Color.Lerp(col, Hex("#D99B26"), 0.85f);
                    }
                    else if (d < rAmberIn)
                    {
                        col = Color.Lerp(Hex("#1E2633"), Hex("#334054"), Mathf.Clamp01(ny * 0.5f + 0.5f));
                    }
                }
                col.a = alpha;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateBloodVignette(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        Color deep = Hex("#8C0808");
        Color bright = Hex("#DC1E1E");
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - c) / c; // -1..1
                float ny = (y - c) / c;
                // Slightly elliptical distance so all 4 edges glow nicely on 16:9
                float d = Mathf.Sqrt(nx * nx * 0.92f + ny * ny * 1.08f);
                float t = Mathf.Clamp01(Mathf.InverseLerp(0.45f, 1.25f, d));
                float a = Mathf.SmoothStep(0f, 1f, t);
                a = Mathf.Pow(a, 1.35f);
                Color col = Color.Lerp(bright, deep, t);
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateCardFrame(int w, int h, Color fillTop, Color fillBot, Color border, Color innerBorder, Color accent)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        int chamfer = 22;
        int borderThick = 4;

        for (int y = 0; y < h; y++)
        {
            float vy = (float)y / (h - 1);
            Color baseFill = Color.Lerp(fillBot, fillTop, vy);
            for (int x = 0; x < w; x++)
            {
                float distEdge = ChamferRectSDF(x, y, w, h, chamfer);
                if (distEdge > 1f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float aa = Mathf.Clamp01(0.5f - distEdge + 0.5f);
                Color col = baseFill;

                // Top glowing accent bar
                if (y >= h - 10 && y <= h - 4 && x > chamfer && x < w - chamfer)
                {
                    col = Color.Lerp(col, accent, 0.85f);
                }

                // Inner subtle hairline border
                if (distEdge > -12f && distEdge <= -10f)
                {
                    col = Blend(col, innerBorder);
                }

                // Outer armored border
                if (distEdge > -borderThick)
                {
                    col = Color.Lerp(border, accent, Mathf.Clamp01(vy * 0.45f));
                }

                // Corner tactical brackets (bright accent ticks at 4 corners)
                bool nearCornerX = x < 34 || x >= w - 34;
                bool nearCornerY = y < 34 || y >= h - 34;
                if (nearCornerX && nearCornerY && distEdge > -9f && distEdge <= -borderThick)
                {
                    col = Color.Lerp(col, accent, 0.72f);
                }

                col.a = 0.96f * aa;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateSliderKnob(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rOuter = size * 0.46f;
        float rRingIn = size * 0.36f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                float a = Mathf.Clamp01(rOuter + 1f - d);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }
                Color col = d > rRingIn ? Hex("#F5B82E") : Hex("#1B2432");
                if (d < rRingIn * 0.42f) col = Hex("#F5B82E");
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateAccentRing(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rOuter = size * 0.495f;
        float rInner = size * 0.452f;
        float rMid = (rOuter + rInner) * 0.5f;
        float halfW = (rOuter - rInner) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                float band = halfW - Mathf.Abs(d - rMid);
                float a = Mathf.Clamp01(band + 1.2f);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }
                float core = Mathf.Clamp01(1f - Mathf.Abs(d - rMid) / (halfW + 0.001f));
                float shade = Mathf.Lerp(0.72f, 1.0f, core);
                tex.SetPixel(x, y, new Color(shade, shade, shade, a));
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateSettingsGearIcon(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rBase = size * 0.34f;
        float rTooth = size * 0.095f;
        float rHole = size * 0.145f;
        float rAmberOut = size * 0.21f;
        float rAmberIn = size * 0.165f;
        int teeth = 8;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                float sector = Mathf.Repeat(ang + Mathf.PI / teeth, (2f * Mathf.PI) / teeth) - Mathf.PI / teeth;
                // Flat-topped trapezoidal gear tooth profile
                float toothWave = Mathf.Clamp01((0.20f - Mathf.Abs(sector)) * 12f);
                float outerR = rBase + toothWave * rTooth;

                float distOut = outerR - d;
                float distIn = d - rHole;
                float sdf = Mathf.Min(distOut, distIn);
                float a = Mathf.Clamp01(sdf + 1.2f);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                float ny = dy / (rBase + rTooth);
                Color steel = Color.Lerp(Hex("#3E4A5C"), Hex("#9AA8BC"), Mathf.Clamp01(ny * 0.5f + 0.55f));
                // Bevel rim shading
                if (distOut < 6f || distIn < 5f)
                    steel = Color.Lerp(Hex("#1B222D"), steel, 0.45f);
                // Recessed riveted track
                if (d > size * 0.245f && d < size * 0.275f)
                    steel = Color.Lerp(steel, Hex("#202733"), 0.55f);
                // 8 subtle rivets
                for (int i = 0; i < teeth; i++)
                {
                    float ra = i * (2f * Mathf.PI / teeth);
                    float rx = Mathf.Cos(ra) * (size * 0.26f);
                    float ry = Mathf.Sin(ra) * (size * 0.26f);
                    float rd = Mathf.Sqrt((dx - rx) * (dx - rx) + (dy - ry) * (dy - ry));
                    if (rd < 5.5f)
                        steel = Color.Lerp(Hex("#CBD5E1"), Hex("#334155"), rd / 5.5f);
                }
                // Warm amber center ring
                if (d >= rAmberIn && d <= rAmberOut)
                    steel = Color.Lerp(Hex("#D97706"), Hex("#FBBF24"), Mathf.Clamp01(ny * 0.5f + 0.55f));

                steel.a = a;
                tex.SetPixel(x, y, steel);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateSwitchWeaponIcon(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float rMid = size * 0.305f;
        float thick = size * 0.056f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Repeat(Mathf.Atan2(dy, dx), 2f * Mathf.PI);

                bool inArc1 = ang >= 0.30f && ang <= 2.40f;
                bool inArc2 = ang >= 3.44f && ang <= 5.54f;
                float arcDist = 999f;
                if (inArc1 || inArc2) arcDist = Mathf.Abs(d - rMid) - thick;

                // Arrowhead 1 at end of Arc 1 (ang = 2.40, tangent CCW)
                float head1 = TriangleSDF(new Vector2(dx, dy),
                    Polar(rMid, 2.76f),
                    Polar(rMid + thick * 2.15f, 2.34f),
                    Polar(rMid - thick * 2.15f, 2.34f));
                // Arrowhead 2 at end of Arc 2 (ang = 5.54, tangent CCW)
                float head2 = TriangleSDF(new Vector2(dx, dy),
                    Polar(rMid, 5.90f),
                    Polar(rMid + thick * 2.15f, 5.48f),
                    Polar(rMid - thick * 2.15f, 5.48f));

                float sdf = Mathf.Min(arcDist, Mathf.Min(head1, head2));
                float a = Mathf.Clamp01(1.3f - sdf);
                if (a <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                bool isTop = (inArc1 || head1 < 1.5f);
                Color c1 = isTop ? Hex("#E2E8F0") : Hex("#FBBF24");
                Color c2 = isTop ? Hex("#64748B") : Hex("#B45309");
                float shade = Mathf.Clamp01((dy / (rMid + thick)) * 0.5f + 0.55f);
                Color col = Color.Lerp(c2, c1, shade);
                if (sdf > -3.5f) col = Color.Lerp(Hex("#111827"), col, 0.35f);
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateHeartIcon(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.SetPixels32(new Color32[size * size]);
        float c = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Exact symmetric heart SDF in normalized space
                float px = Mathf.Abs((x - c) / (size * 0.36f));
                float py = (y - c + size * 0.16f) / (size * 0.36f);
                float d;
                if (py + px > 1.0f)
                {
                    float dx = px - 0.50f;
                    float dy = py - 0.72f;
                    d = Mathf.Sqrt(dx * dx + dy * dy) - 0.54f;
                }
                else
                {
                    float dx = px - 0.50f;
                    float dy = py - 0.72f;
                    float dLobe = Mathf.Sqrt(dx * dx + dy * dy) - 0.54f;
                    float dTri = (px - py) * 0.70710678f - 0.16f;
                    // Smooth blend between classic lobes and bottom tip
                    d = py > 0.42f ? dLobe : Mathf.Min(dLobe, dTri);
                }

                // True Euclidean SDF heart (Inigo Quilez formula)
                float qx = Mathf.Abs((x - c) / (size * 0.42f));
                float qy = (y - c + size * 0.28f) / (size * 0.42f);
                if (qy + qx > 1.0f)
                {
                    float dx = qx - 0.25f;
                    float dy = qy - 0.75f;
                    d = Mathf.Sqrt(dx * dx + dy * dy) - 0.35355339f;
                }
                else
                {
                    float dx1 = qx;
                    float dy1 = qy - 1.0f;
                    float d1 = dx1 * dx1 + dy1 * dy1;
                    float m = 0.5f * Mathf.Max(qx + qy, 0.0f);
                    float dx2 = qx - m;
                    float dy2 = qy - m;
                    float d2 = dx2 * dx2 + dy2 * dy2;
                    d = Mathf.Sqrt(Mathf.Min(d1, d2)) * Mathf.Sign(qx - qy);
                }

                float distPx = d * (size * 0.42f);
                // Slight outward plumpness for bold HUD readability
                distPx -= size * 0.045f;
                float aa = Mathf.Clamp01(1.3f - distPx);
                if (aa <= 0.001f) continue;

                float ny = (y - c) / (size * 0.40f);
                Color col = Color.Lerp(Hex("#991B1B"), Hex("#EF4444"), Mathf.Clamp01(ny * 0.6f + 0.55f));
                // Specular gloss on upper-left lobe
                float lx = (x - c + size * 0.17f) / (size * 0.14f);
                float ly = (y - c - size * 0.14f) / (size * 0.10f);
                float spec = lx * lx + ly * ly;
                if (spec < 1f)
                    col = Color.Lerp(col, new Color(1f, 0.85f, 0.85f, 1f), (1f - spec) * 0.48f);

                // Dark gunmetal outer armored bevel rim
                if (distPx > -10f)
                    col = Color.Lerp(Hex("#3B0A0E"), Hex("#7F1D1D"), Mathf.Clamp01(ny + 0.5f));
                if (distPx > -4f)
                    col = Color.Lerp(Hex("#1F2937"), Hex("#94A3B8"), Mathf.Clamp01(ny * 0.5f + 0.5f));

                // Clean crisp white medic cross centered slightly below notch
                float cx = Mathf.Abs(x - c);
                float cy = Mathf.Abs(y - (c - size * 0.01f));
                bool crossH = cx < size * 0.115f && cy < size * 0.038f;
                bool crossV = cy < size * 0.115f && cx < size * 0.038f;
                if (crossH || crossV)
                    col = Color.Lerp(Hex("#E2E8F0"), Color.white, Mathf.Clamp01(ny + 0.6f));

                col.a = aa;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateAmmoIcon(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] clear = new Color32[size * size];
        tex.SetPixels32(clear);

        float c = (size - 1) * 0.5f;
        float angle = -0.35f; // slight tactical tilt
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        float[] offsetsX = { -size * 0.20f, 0f, size * 0.20f };
        float[] offsetsY = { -size * 0.03f, size * 0.04f, -size * 0.03f };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Color best = Color.clear;
                for (int b = 0; b < 3; b++)
                {
                    float dx = x - c;
                    float dy = y - c;
                    float lx = dx * cos - dy * sin - offsetsX[b];
                    float ly = dx * sin + dy * cos - offsetsY[b];

                    float w = size * 0.068f;
                    float casingBot = -size * 0.30f;
                    float casingTop = size * 0.06f;
                    float tipTop = size * 0.34f;

                    float halfW;
                    bool isTip = false;
                    bool isRim = false;
                    if (ly < casingBot || ly > tipTop) continue;
                    if (ly <= casingBot + size * 0.045f)
                    {
                        halfW = w * 1.12f;
                        isRim = true;
                    }
                    else if (ly <= casingTop)
                    {
                        halfW = w;
                    }
                    else if (ly <= casingTop + size * 0.055f)
                    {
                        // Shoulder taper
                        float t = Mathf.InverseLerp(casingTop, casingTop + size * 0.055f, ly);
                        halfW = Mathf.Lerp(w, w * 0.72f, t);
                    }
                    else
                    {
                        // Ogive bullet tip
                        isTip = true;
                        float t = Mathf.InverseLerp(casingTop + size * 0.055f, tipTop, ly);
                        halfW = w * 0.72f * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t));
                    }

                    float aa = Mathf.Clamp01(halfW - Mathf.Abs(lx) + 1.2f);
                    if (aa <= 0.001f) continue;

                    float u = Mathf.Clamp(lx / Mathf.Max(1f, halfW), -1f, 1f);
                    float cyl = Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
                    Color col;
                    if (isTip)
                    {
                        col = Color.Lerp(Hex("#7C2D12"), Hex("#FB923C"), cyl * 0.85f);
                        if (u > -0.48f && u < -0.10f) col = Color.Lerp(col, Hex("#FED7AA"), 0.55f);
                    }
                    else if (isRim)
                    {
                        col = Color.Lerp(Hex("#451A03"), Hex("#D97706"), cyl);
                    }
                    else
                    {
                        col = Color.Lerp(Hex("#78350F"), Hex("#FBBF24"), cyl);
                        if (u > -0.52f && u < -0.12f) col = Color.Lerp(col, Hex("#FEF3C7"), 0.65f);
                    }

                    if (halfW - Mathf.Abs(lx) < 2.4f)
                        col = Color.Lerp(Hex("#1C1917"), col, 0.35f);

                    col.a = aa;
                    best = Blend(best, col);
                }
                if (best.a > 0.001f) tex.SetPixel(x, y, best);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateBossAlertIcon(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.SetPixels32(new Color32[size * size]);
        float c = (size - 1) * 0.5f;
        Vector2 pTop = new Vector2(0f, size * 0.38f);
        Vector2 pLeft = new Vector2(-size * 0.42f, -size * 0.32f);
        Vector2 pRight = new Vector2(size * 0.42f, -size * 0.32f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x - c, y - c);
                float tri = TriangleSDF(p, pTop, pLeft, pRight) - 10f; // rounded corners
                Color col = Color.clear;

                // Soft outer crimson warning halo
                if (tri > 0f && tri < 28f)
                {
                    float g = 1f - tri / 28f;
                    col = new Color(0.95f, 0.14f, 0.14f, g * g * 0.45f);
                }

                float aa = Mathf.Clamp01(1.3f - tri);
                if (aa > 0.001f)
                {
                    Color fill = Color.Lerp(Hex("#1F070A"), Hex("#3B0A11"), Mathf.Clamp01((p.y / size) + 0.5f));
                    if (tri > -14f)
                        fill = Color.Lerp(Hex("#DC2626"), Hex("#FBBF24"), Mathf.Clamp01((p.y / size) + 0.65f) * 0.45f);
                    else if (tri > -20f)
                        fill = Hex("#EF4444");

                    // Exclamation stem
                    bool inStem = Mathf.Abs(p.x) < size * 0.052f && p.y > -size * 0.06f && p.y < size * 0.21f;
                    bool inDot = Mathf.Sqrt(p.x * p.x + (p.y + size * 0.17f) * (p.y + size * 0.17f)) < size * 0.056f;
                    if (inStem || inDot)
                        fill = Color.Lerp(Hex("#FBBF24"), Hex("#FEF3C7"), Mathf.Clamp01((p.y / size) + 0.6f));

                    fill.a = aa;
                    col = Blend(col, fill);
                }

                if (col.a > 0.001f) tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateDefeatSkullIcon(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.SetPixels32(new Color32[size * size]);
        float c = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                Color col = Color.clear;

                // Octagonal dark gunmetal backing shield with crimson rim
                int pad = (int)(size * 0.06f);
                int shSz = size - pad * 2;
                float shield = ChamferRectSDF(x - pad, y - pad, shSz, shSz, 46);
                if (x >= pad && x < size - pad && y >= pad && y < size - pad)
                {
                    float sa = Mathf.Clamp01(1.2f - shield);
                    if (sa > 0.001f)
                    {
                        float gradY = Mathf.Clamp01(dy / size + 0.55f);
                        Color sc = Color.Lerp(Hex("#14070A"), Hex("#2D1117"), gradY);
                        if (shield > -10f) sc = Color.Lerp(Hex("#991B1B"), Hex("#EF4444"), gradY);
                        else if (shield > -16f) sc = Hex("#3B0A0F");
                        else if (shield > -20f) sc = new Color(0.55f, 0.14f, 0.16f, 1f);
                        sc.a = sa * 0.98f;
                        col = sc;
                    }
                }

                // Sculpted skull: cranium + wider cheekbones + tapered jaw
                float dHead = Mathf.Sqrt(dx * dx * 0.94f + (dy - size * 0.08f) * (dy - size * 0.08f)) - size * 0.225f;
                float dCheekL = Mathf.Sqrt((dx + size * 0.115f) * (dx + size * 0.115f) + (dy + size * 0.03f) * (dy + size * 0.03f)) - size * 0.095f;
                float dCheekR = Mathf.Sqrt((dx - size * 0.115f) * (dx - size * 0.115f) + (dy + size * 0.03f) * (dy + size * 0.03f)) - size * 0.095f;
                float jawHalfW = Mathf.Lerp(size * 0.105f, size * 0.135f, Mathf.Clamp01((dy + size * 0.24f) / (size * 0.16f)));
                float jawX = Mathf.Abs(dx) - jawHalfW;
                float jawY = Mathf.Abs(dy + size * 0.17f) - size * 0.082f;
                float dJaw = Mathf.Max(jawX, jawY) - 8f;
                float dSkull = Mathf.Min(Mathf.Min(dHead, dJaw), Mathf.Min(dCheekL, dCheekR));
                float ska = Mathf.Clamp01(1.3f - dSkull);
                if (ska > 0.001f)
                {
                    float ny = Mathf.Clamp01((dy + size * 0.25f) / (size * 0.56f));
                    float radShade = Mathf.Clamp01(1f - Mathf.Abs(dx) / (size * 0.30f));
                    Color bone = Color.Lerp(Hex("#5B687C"), Hex("#DCE3EE"), ny * 0.65f + radShade * 0.35f);
                    if (dSkull > -6f) bone = Color.Lerp(Hex("#111827"), bone, 0.40f);

                    // Subtle diagonal forehead crack
                    float crackX = -size * 0.055f + (dy - size * 0.16f) * 0.35f;
                    if (dy > size * 0.11f && dy < size * 0.28f && Mathf.Abs(dx - crackX) < 2.1f)
                        bone = Hex("#0F172A");

                    // Eye sockets (glowing crimson with soft inner iris)
                    float eL = Mathf.Sqrt((dx + size * 0.092f) * (dx + size * 0.092f) * 0.90f + (dy - size * 0.015f) * (dy - size * 0.015f));
                    float eR = Mathf.Sqrt((dx - size * 0.092f) * (dx - size * 0.092f) * 0.90f + (dy - size * 0.015f) * (dy - size * 0.015f));
                    float eyeR = size * 0.068f;
                    float ed = Mathf.Min(eL, eR);
                    if (ed < eyeR)
                    {
                        if (ed < eyeR * 0.42f) bone = Hex("#FF7B7B");
                        else if (ed < eyeR * 0.72f) bone = Hex("#DC2626");
                        else bone = Hex("#220508");
                    }

                    // Inverted-heart nasal cavity
                    float dNose = TriangleSDF(new Vector2(dx, dy + size * 0.075f),
                        new Vector2(0f, size * 0.036f),
                        new Vector2(-size * 0.033f, -size * 0.028f),
                        new Vector2(size * 0.033f, -size * 0.028f));
                    if (dNose < 1.5f) bone = Hex("#15070A");

                    // Clean symmetric vertical teeth slits (4 dark dividers -> 5 neat teeth)
                    if (dy < -size * 0.15f && dy > -size * 0.242f && Mathf.Abs(dx) < size * 0.092f)
                    {
                        float[] slits = { -0.062f, -0.021f, 0.021f, 0.062f };
                        foreach (float sx in slits)
                        {
                            if (Mathf.Abs(dx - sx * size) < 2.8f)
                                bone = Hex("#15070A");
                        }
                    }

                    bone.a = ska;
                    col = Blend(col, bone);
                }

                if (col.a > 0.001f) tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateBattleDossierPlate(int w, int h, bool isVictory)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        int chamfer = 42;
        Color bodyTop    = isVictory ? Hex("#141E2C") : Hex("#1B0D12");
        Color bodyBot    = isVictory ? Hex("#090E16") : Hex("#0E0609");
        Color frameOuter = isVictory ? Hex("#C88A1E") : Hex("#B91C1C");
        Color frameHigh  = isVictory ? Hex("#FDE68A") : Hex("#F87171");
        Color frameDark  = isVictory ? Hex("#2C2111") : Hex("#2B0A0D");
        Color glowCol    = isVictory ? Hex("#F59E0B") : Hex("#DC2626");
        Color glowAlt    = isVictory ? Hex("#10B981") : Hex("#7F1D1D");
        Color stripeA    = isVictory ? new Color(0.95f, 0.68f, 0.14f, 0.34f) : new Color(0.86f, 0.15f, 0.15f, 0.34f);
        Color stripeB    = new Color(0.03f, 0.04f, 0.06f, 0.38f);

        for (int y = 0; y < h; y++)
        {
            float vy = (float)y / (h - 1);
            // Brushed metal horizontal grain (deterministic hash)
            float hGrain = Mathf.Sin(y * 1.9f) * 0.008f + Mathf.Sin(y * 5.7f + 1.3f) * 0.006f;
            float scanline = (y % 4 == 0) ? -0.012f : 0f;

            for (int x = 0; x < w; x++)
            {
                float vx = (float)x / (w - 1);
                float dist = ChamferRectSDF(x, y, w, h, chamfer);
                if (dist > 1.5f) { tex.SetPixel(x, y, Color.clear); continue; }

                float aa = Mathf.Clamp01(1.2f - dist);
                Color col = Color.Lerp(bodyBot, bodyTop, vy);

                // Radial triumph / dread top-center glow
                float gx = (vx - 0.5f) * 1.45f;
                float gy = (vy - 0.88f) * 1.95f;
                float gd = Mathf.Sqrt(gx * gx + gy * gy);
                float glow = Mathf.Pow(Mathf.Clamp01(1f - gd), 2.1f);
                col = Color.Lerp(col, glowCol, glow * (isVictory ? 0.24f : 0.28f));

                // Secondary subtle lower-edge rim glow
                float bGlow = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(vy - 0.08f) * 3.4f), 2f) * (1f - Mathf.Abs(vx - 0.5f) * 1.4f);
                col = Color.Lerp(col, glowAlt, Mathf.Max(0f, bGlow) * 0.14f);

                // Micro brushed metal grain + subtle diagonal sheen + scanline
                float noise = (Mathf.Sin(x * 0.09f + y * 0.03f) * 0.006f) + hGrain + scanline;
                float sheen = Mathf.Exp(-Mathf.Pow((vx - 0.35f + vy * 0.25f) * 3.2f, 2f)) * 0.035f;
                col = new Color(
                    Mathf.Clamp01(col.r + noise + sheen),
                    Mathf.Clamp01(col.g + noise + sheen),
                    Mathf.Clamp01(col.b + noise + sheen),
                    0.985f);

                // Corner vignette darkening inside plate
                float cornerDark = Mathf.Pow(Mathf.Clamp01(Vector2.Distance(new Vector2(vx, vy), new Vector2(0.5f, 0.5f)) - 0.38f) * 2.2f, 1.5f);
                col = Color.Lerp(col, new Color(0.01f, 0.01f, 0.02f, 1f), cornerDark * 0.42f);

                // Upper shoulder military hazard chevron bands (top-left & top-right)
                bool inShoulderBand = y >= h - 46 && y <= h - 14 && (x < 250 || x > w - 250) && dist < -10f;
                if (inShoulderBand)
                {
                    int dir = x < w / 2 ? 1 : -1;
                    float pattern = Mathf.Repeat((x * dir + y * 0.85f), 28f);
                    Color st = pattern < 14f ? stripeA : stripeB;
                    float edgeFade = x < w / 2
                        ? Mathf.InverseLerp(250f, 150f, x)
                        : Mathf.InverseLerp(w - 250f, w - 150f, x);
                    st.a *= Mathf.Clamp01(edgeFade);
                    col = Blend(col, st);
                }

                // Inner recessed technical frame line
                if (dist > -22f && dist <= -19f)
                    col = Blend(col, new Color(frameOuter.r, frameOuter.g, frameOuter.b, 0.42f));

                // Dark metallic bevel channel
                if (dist > -14f && dist <= -8f)
                    col = frameDark;

                // Primary beveled armored border
                if (dist > -8f)
                {
                    float bevelT = Mathf.Clamp01(vy * 0.7f + (1f - Mathf.Abs(vx - 0.5f)) * 0.3f);
                    col = Color.Lerp(frameOuter * 0.72f, frameHigh, bevelT * 0.65f);
                    if (dist > -2.5f) col = Color.Lerp(frameDark, col, 0.45f);
                }

                // Corner riveted steel plates
                int[][] corners = {
                    new[]{ 48, 48 }, new[]{ w - 48, 48 },
                    new[]{ 48, h - 48 }, new[]{ w - 48, h - 48 }
                };
                foreach (var pt in corners)
                {
                    float rd = Vector2.Distance(new Vector2(x, y), new Vector2(pt[0], pt[1]));
                    if (rd < 7.5f)
                    {
                        float rn = rd / 7.5f;
                        Color rivet = Color.Lerp(frameHigh, frameDark, rn * rn);
                        if (rd < 3.0f) rivet = Color.Lerp(rivet, Color.white, 0.35f);
                        col = Color.Lerp(col, rivet, Mathf.Clamp01(7.5f - rd));
                    }
                }

                col.a = 0.99f * aa;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }


    private static Texture2D GenerateRibbonBanner(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels32(new Color32[w * h]);
        float cy = (h - 1) * 0.5f;

        for (int y = 0; y < h; y++)
        {
            float vy = (float)y / (h - 1);
            for (int x = 0; x < w; x++)
            {
                float vx = (float)x / (w - 1);
                // Tapered chevron ribbon wings: inward notch at left & right edges
                float notchL = (1f - Mathf.Abs(y - cy) / cy) * 34f;
                float leftBound = notchL;
                float rightBound = w - 1 - notchL;
                float topBound = h - 4;
                float botBound = 4;

                // Slight center arch lift for dynamic military banner shape
                if (x < leftBound || x > rightBound || y < botBound || y > topBound) continue;

                float dEdge = Mathf.Min(Mathf.Min(x - leftBound, rightBound - x), Mathf.Min(y - botBound, topBound - y));
                float aa = Mathf.Clamp01(dEdge + 0.5f);

                // Vertical metallic sheen gradient (neutral white/silver so UI Image.color tints cleanly)
                float shade = Mathf.Lerp(0.58f, 1.0f, Mathf.Sin(vy * Mathf.PI));
                // Darken outer side wings for subtle 3D fold depth
                float wing = Mathf.Clamp01(Mathf.Abs(vx - 0.5f) * 2f);
                shade *= Mathf.Lerp(1.0f, 0.72f, wing * wing);
                // Crisp bright top & bottom edge highlight rails
                if (y >= topBound - 5 || y <= botBound + 5)
                    shade = Mathf.Lerp(shade, 1.15f, 0.55f);
                if (y >= topBound - 2 || y <= botBound + 2)
                    shade *= 0.42f;

                float v = Mathf.Clamp01(shade);
                tex.SetPixel(x, y, new Color(v, v, v, aa));
            }
        }
        tex.Apply();
        return tex;
    }

    private static Vector2 Polar(float radius, float angleRad)
    {
        return new Vector2(Mathf.Cos(angleRad) * radius, Mathf.Sin(angleRad) * radius);
    }

    private static float TriangleSDF(Vector2 p, Vector2 p0, Vector2 p1, Vector2 p2)
    {
        Vector2 e0 = p1 - p0, e1 = p2 - p1, e2 = p0 - p2;
        Vector2 v0 = p - p0, v1 = p - p1, v2 = p - p2;
        Vector2 pq0 = v0 - e0 * Mathf.Clamp01(Vector2.Dot(v0, e0) / Vector2.Dot(e0, e0));
        Vector2 pq1 = v1 - e1 * Mathf.Clamp01(Vector2.Dot(v1, e1) / Vector2.Dot(e1, e1));
        Vector2 pq2 = v2 - e2 * Mathf.Clamp01(Vector2.Dot(v2, e2) / Vector2.Dot(e2, e2));
        float s = Mathf.Sign(e0.x * e2.y - e0.y * e2.x);
        Vector2 d0 = new Vector2(Vector2.Dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x));
        Vector2 d1 = new Vector2(Vector2.Dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x));
        Vector2 d2 = new Vector2(Vector2.Dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x));
        float minSq = Mathf.Min(d0.x, Mathf.Min(d1.x, d2.x));
        float minSide = Mathf.Min(d0.y, Mathf.Min(d1.y, d2.y));
        return -Mathf.Sqrt(minSq) * Mathf.Sign(minSide);
    }

    private static float ChamferRectSDF(int x, int y, int w, int h, int chamfer)
    {
        float cx = Mathf.Min(x, w - 1 - x);
        float cy = Mathf.Min(y, h - 1 - y);
        float dRect = -Mathf.Min(cx, cy);
        float dDiag = (chamfer - (cx + cy)) * 0.70710678f;
        return Mathf.Max(dRect, dDiag);
    }

    private static Color Blend(Color dst, Color src)
    {
        float a = src.a + dst.a * (1f - src.a);
        if (a <= 0.0001f) return Color.clear;
        return new Color(
            (src.r * src.a + dst.r * dst.a * (1f - src.a)) / a,
            (src.g * src.a + dst.g * dst.a * (1f - src.a)) / a,
            (src.b * src.a + dst.b * dst.a * (1f - src.a)) / a,
            a);
    }

    private static Color Hex(string hex)
    {
        return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
    }

    private static void SavePng(string fileName, Texture2D tex)
    {
        string path = Path.Combine(OutputDir, fileName);
        File.WriteAllBytes(path, tex.EncodeToPNG());
    }

    private static void EnsureDir(string path)
    {
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
    }
}
