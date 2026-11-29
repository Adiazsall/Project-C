using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Nivells d'una sola pantalla: centra la càmera sobre el tilemap del nivell i tria la mida de pantalla
// més petita on hi cap (un nivell compacte es veu més de prop, un de gran més de lluny).
// També es pot fer servir a l'editor: clic dret al component > Centrar al nivell.
[RequireComponent(typeof(Camera), typeof(PixelPerfectCamera))]
public class LevelCamera : MonoBehaviour
{
    [SerializeField] private Tilemap nivell;

    // Resolucions de referència permeses, de petita a gran. Totes escalen per múltiples sencers a 1080p:
    // 640x360 = 27x15 cel·les (x3), 960x540 = 40x22 cel·les (x2)
    [SerializeField] private Vector2Int[] resolucions = { new Vector2Int(640, 360), new Vector2Int(960, 540) };

    // Cel·les per banda que la càmera pot deixar fora. La pantalla no fa un nombre sencer de cel·les
    // (26,67 x 15), així que el nivell es pinta una mica més gran i la càmera retalla la paret exterior
    // en lloc de deixar una franja buida. Amb 1: nivells de 28x17 (petit) o 42x24 (gran)
    [SerializeField] private float vora = 1f;

    void Start()
    {
        Centrar();
    }

    [ContextMenu("Centrar al nivell")]
    public void Centrar()
    {
        if (nivell == null)
        {
            Debug.LogWarning("LevelCamera: arrossega el Tilemap del nivell (Terra) al camp Nivell.");
            return;
        }

        // Ajusta els límits del tilemap a les cel·les que realment estan pintades
        nivell.CompressBounds();
        Bounds limits = nivell.localBounds;
        Vector3 centre = nivell.transform.TransformPoint(limits.center);

        PixelPerfectCamera pp = GetComponent<PixelPerfectCamera>();
        float ppu = pp.assetsPPU;

#if UNITY_EDITOR
        // Perquè el canvi fet des del menú de l'editor es pugui desfer i es desi amb l'escena
        UnityEditor.Undo.RecordObjects(new Object[] { transform, pp }, "Centrar càmera al nivell");
#endif

        Vector2Int resolucio = TriarResolucio(limits.size, ppu);
        pp.refResolutionX = resolucio.x;
        pp.refResolutionY = resolucio.y;

        // Arrodonim a un píxel d'art (1/24 d'unitat) perquè la graella de tiles quadri amb la de la pantalla
        float x = Mathf.Round(centre.x * ppu) / ppu;
        float y = Mathf.Round(centre.y * ppu) / ppu;
        transform.position = new Vector3(x, y, transform.position.z);
    }

    // La primera resolució (de petita a gran) on hi cap el nivell. El que es veu, en cel·les,
    // és resolució / píxels per cel·la: 640/24 x 360/24 = 26,7 x 15
    private Vector2Int TriarResolucio(Vector3 midaNivell, float ppu)
    {
        foreach (Vector2Int r in resolucions)
        {
            // Restem la vora de cada banda: aquesta part del nivell pot quedar fora de pantalla
            if (midaNivell.x - 2f * vora <= r.x / ppu && midaNivell.y - 2f * vora <= r.y / ppu)
            {
                return r;
            }
        }

        Vector2Int mesGran = resolucions[resolucions.Length - 1];
        Debug.LogWarning("El nivell fa " + midaNivell.x + "x" + midaNivell.y + " cel·les i no cap ni a la pantalla més gran ("
            + (mesGran.x / ppu + 2f * vora).ToString("F1") + "x" + (mesGran.y / ppu + 2f * vora).ToString("F1") + " amb la vora).");
        return mesGran;
    }
}
