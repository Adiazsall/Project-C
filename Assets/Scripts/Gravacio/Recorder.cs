using UnityEngine;

// Grava els InputFrames del jugador (màxim duradaMaxima segons).
[RequireComponent(typeof(CharacterMotor))]
public class Recorder : MonoBehaviour
{
    public float duradaMaxima = 60f;

    // La plataforma on es gravaria si ara es prem la tecla. Es tria cada tic a TriarPlataforma
    public CloneSpawnPlatform PlataformaActual { get; private set; }

    public bool Gravant => gravacioActual != null;
    public float TempsRestant => Gravant ? duradaMaxima - gravacioActual.Durada : 0f;

    public event System.Action<CloneSpawnPlatform> GravacioIniciada;
    public event System.Action<CloneSpawnPlatform, Recording> GravacioAcabada;

    private CharacterMotor motor;
    private Rigidbody2D rb;
    private Collider2D col;
    private ContactFilter2D filtrePlataformes;
    private readonly Collider2D[] resultats = new Collider2D[8];
    private Recording gravacioActual;
    private CloneSpawnPlatform plataformaOrigen;
    private int maxFrames;

    void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // Les zones de les plataformes són triggers: aquest cop sí que els volem
        filtrePlataformes = ContactFilter2D.noFilter;
        filtrePlataformes.useTriggers = true;
    }

    void FixedUpdate()
    {
        // Mentre es grava, la plataforma queda fixada a la d'origen (i es veu marcada tota l'estona)
        if (Gravant) return;

        Seleccionar(TriarPlataforma());
    }

    // De les zones de plataforma que toquem, la que té el centre més a prop del jugador.
    // Es mira cada tic (com el botó), així no depèn de l'ordre en què s'ha entrat i sortit de cada zona
    private CloneSpawnPlatform TriarPlataforma()
    {
        CloneSpawnPlatform millor = null;
        float millorDistancia = float.MaxValue;

        int n = col.Overlap(filtrePlataformes, resultats);
        for (int i = 0; i < n; i++)
        {
            Collider2D c = resultats[i];
            // Només la zona (trigger), no la part sòlida de la plataforma
            if (!c.isTrigger) continue;

            CloneSpawnPlatform plataforma = c.GetComponent<CloneSpawnPlatform>();
            if (plataforma == null) continue;

            float distancia = Mathf.Abs(c.bounds.center.x - rb.position.x);
            if (distancia < millorDistancia)
            {
                millor = plataforma;
                millorDistancia = distancia;
            }
        }
        return millor;
    }

    // Canvia la plataforma seleccionada i n'actualitza l'aspecte (només quan canvia)
    private void Seleccionar(CloneSpawnPlatform plataforma)
    {
        if (plataforma == PlataformaActual) return;

        if (PlataformaActual != null) PlataformaActual.Marcar(false);
        if (plataforma != null) plataforma.Marcar(true);
        PlataformaActual = plataforma;
    }

    // Ens subscrivim a l'event del motor: cada cop que aplica un frame, ens el passa
    private void OnEnable()
    {
        motor.FrameAplicat += RegistrarFrame;
    }

    private void OnDisable()
    {
        motor.FrameAplicat -= RegistrarFrame;
    }

    // La crida el PlayerController quan es prem la tecla de gravar
    public void Alternar()
    {
        if (Gravant)
        {
            Aturar();
        }
        else
        {
            Iniciar();
        }
    }

    private void Iniciar()
    {
        if (PlataformaActual == null)
        {
            Debug.Log("Has d'estar sobre una plataforma de clon per gravar");
            return;
        }

        plataformaOrigen = PlataformaActual;
        gravacioActual = new Recording(rb.position, rb.linearVelocity);
        maxFrames = Mathf.RoundToInt(duradaMaxima / Time.fixedDeltaTime);

        Debug.Log("Gravant a " + plataformaOrigen.name + "...");
        GravacioIniciada?.Invoke(plataformaOrigen);
    }

    private void Aturar()
    {
        Recording gravacio = gravacioActual;
        CloneSpawnPlatform plataforma = plataformaOrigen;

        gravacioActual = null;
        plataformaOrigen = null;

        Debug.Log("Gravació acabada a " + plataforma.name + ": " + gravacio.Durada.ToString("F1") + " s");
        GravacioAcabada?.Invoke(plataforma, gravacio);
    }

    // Descarta la gravació en curs sense desar-la (per exemple, si el jugador mor)
    public void Cancelar()
    {
        if (!Gravant) return;

        Debug.Log("Gravació descartada a " + plataformaOrigen.name);
        gravacioActual = null;
        plataformaOrigen = null;
    }

    private void RegistrarFrame(InputFrame frame)
    {
        if (!Gravant) return;

        gravacioActual.frames.Add(frame);

        if (gravacioActual.frames.Count >= maxFrames)
        {
            Aturar();
        }
    }
}
