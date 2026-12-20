using System.IO;
using UnityEditor;
using UnityEngine;

public class ResourcesSpritePostprocessor : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        string normalized = assetPath.Replace('\\', '/');
        if (!normalized.StartsWith("Assets/Resources/UI/") &&
            !normalized.StartsWith("Assets/Resources/ShopIcons/"))
        {
            return;
        }

        TextureImporter importer = assetImporter as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;

        string fileName = Path.GetFileName(normalized).ToLowerInvariant();
        if (fileName == "ui_panel_frame.png")
            importer.spriteBorder = new Vector4(28, 28, 28, 28);
        else if (fileName == "ui_card_frame.png")
            importer.spriteBorder = new Vector4(20, 20, 20, 20);
        else if (fileName == "ui_btn_frame.png")
            importer.spriteBorder = new Vector4(18, 14, 18, 14);
        else if (fileName == "ui_bar_frame.png")
            importer.spriteBorder = new Vector4(10, 8, 10, 8);
        else if (fileName == "hud_card_buff_frame.png" || fileName == "hud_card_skill_frame.png")
            importer.spriteBorder = new Vector4(28, 28, 28, 28);
        else
            importer.spriteBorder = Vector4.zero;
    }
}
