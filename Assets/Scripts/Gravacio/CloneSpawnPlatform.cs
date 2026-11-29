using UnityEngine;

// Plataforma on el jugador pot gravar un clon. Una gravació per plataforma i clon.
public class CloneSpawnPlatform : MonoBehaviour
{
    public CloneController prefabClon;

    // SerializeField perquè es vegi a l'Inspector mentre jugues (frames gravats, posició inicial...)
    [SerializeField] private Recording gravacio;
    private CloneController clon;

    // Sprite quan el jugador hi és a sobre i gravaria aquí (mateixa mida de llenç que el normal)
    public Sprite spriteSeleccionada;
    private SpriteRenderer sprite;
    private Sprite spriteNormal;

    public Recording Gravacio => gravacio;
    public CloneController Clon => clon;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) spriteNormal = sprite.sprite;
    }

    public void GuardarGravacio(Recording novaGravacio)
    {
        gravacio = novaGravacio;

        if (clon == null)
        {
            clon = Instantiate(prefabClon, gravacio.posicioInicial, Quaternion.identity);
            clon.name = "Clon " + name;
        }
        clon.Configurar(gravacio);
    }

    // Mentre es torna a gravar aquí, el clon antic s'amaga. Si la gravació es desa, GuardarGravacio
    // el reutilitza amb la nova; si es descarta, el reinici (Esperar) el torna a mostrar tal com era
    public void AmagarClon()
    {
        if (clon != null)
        {
            clon.gameObject.SetActive(false);
        }
    }

    // La crida el Recorder quan aquesta plataforma passa a ser (o deixa de ser) la seleccionada
    public void Marcar(bool seleccionada)
    {
        if (sprite == null || spriteSeleccionada == null) return;
        sprite.sprite = seleccionada ? spriteSeleccionada : spriteNormal;
    }
}
