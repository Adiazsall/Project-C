using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Configura la càmera de l'escena oberta per a pixel art de 24 px per cel·la.
// S'executa un cop a cada escena (Tools > Configurar Pixel Perfect).
public static class PixelPerfectSetup
{
    const int PixelsPerUnit = 24;     // mida d'una cel·la en píxels: tot l'art ha de tenir aquest PPU
    const int ResolucioX = 640;       // resolució "interna" del joc: 640x360 = 26,7 x 15 cel·les
    const int ResolucioY = 360;       // s'escala x3 a 1080p, x4 a 1440p i x6 a 4K

    [MenuItem("Tools/Configurar Pixel Perfect")]
    public static void Configurar()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("No hi ha cap càmera amb el tag MainCamera a l'escena.");
            return;
        }

        Undo.RecordObject(camera, "Configurar Pixel Perfect");

        camera.orthographic = true;
        // Mida ortogràfica = meitat de l'alçada visible en unitats: (360 / 2) / 24 = 7,5 cel·les
        camera.orthographicSize = (ResolucioY / 2f) / PixelsPerUnit;
        // Eliminem antialiasing i l'HDR per no difuminar les vores dels píxels
        camera.allowHDR = false;
        camera.allowMSAA = false;
        camera.allowDynamicResolution = false;

        PixelPerfectCamera pp = camera.GetComponent<PixelPerfectCamera>();
        if (pp == null)
        {
            pp = Undo.AddComponent<PixelPerfectCamera>(camera.gameObject);
        }
        else
        {
            Undo.RecordObject(pp, "Configurar Pixel Perfect");
        }

        pp.assetsPPU = PixelsPerUnit;
        pp.refResolutionX = ResolucioX;
        pp.refResolutionY = ResolucioY;
        // Cada sprite es dibuixa alineat a la graella de píxels de la pantalla (sense píxels "partits")
        pp.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;
        // Si la finestra no és un múltiple exacte de 640x360, posa franges negres en lloc de deformar
        pp.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;

        EditorSceneManager.MarkSceneDirty(camera.gameObject.scene);
        Debug.Log("Pixel Perfect configurat a " + camera.gameObject.scene.name + ": 24 PPU, 640x360.");
    }
}
