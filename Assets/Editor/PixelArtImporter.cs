using UnityEditor;
using UnityEngine;

// S'executa cada cop que Unity importa una imatge. Si és dins d'Assets/Sprites (menys PlaceHolder),
// li posa la configuració de pixel art: 24 píxels = 1 cel·la, sense difuminar i sense comprimir.
// Així no cal recordar-se de canviar-ho a mà cada cop que s'afegeix un sprite nou.
public class PixelArtImporter : AssetPostprocessor
{
    const string Carpeta = "Assets/Sprites/";
    const string Excloure = "Assets/Sprites/PlaceHolder/";
    const int PixelsPerUnit = 24;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Carpeta) || assetPath.StartsWith(Excloure)) return;

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = PixelsPerUnit;               // 24 px d'art = 1 unitat = 1 cel·la
        importer.filterMode = FilterMode.Point;                     // píxels nítids, no Bilinear
        importer.textureCompression = TextureImporterCompression.Uncompressed; // sense artefactes de color
        importer.mipmapEnabled = false;                             // a mida fixa no calen i difuminen
    }
}
