using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Coordina el cicle de gravació del nivell:
//  - En començar a gravar: reinicia el món i posa a reproduir tots els altres clons.
//  - En acabar: desa el clon, reinicia el món, torna els clons a mode espera i el jugador a l'inici.
//  - Si el jugador mor: descarta la gravació (si n'hi ha) i reinicia el nivell igual.
//  - Si el jugador arriba a la sortida: carrega el nivell següent (ordre de la llista d'escenes de Build Profiles).
public class LevelManager : MonoBehaviour
{
    [SerializeField] private Recorder jugador;

    // Segons entre arribar a la sortida i canviar d'escena, perquè es vegi què ha passat
    [SerializeField] private float esperaSortida = 0.75f;
    private bool sortint;

    private CharacterMotor motorJugador;
    private SolidWhenIdle solidesaJugador;
    private Vector2 posicioInicialJugador;
    private CloneSpawnPlatform[] plataformes;
    private IResettable[] reiniciables;
    private UnityEngine.InputSystem.InputAction pausa;

    void Awake()
    {
        motorJugador = jugador.GetComponent<CharacterMotor>();
        solidesaJugador = jugador.GetComponent<SolidWhenIdle>();
        pausa = UnityEngine.InputSystem.InputSystem.actions.FindAction("Jugador/Pausa", true);
    }

    private void OnEnable()
    {
        jugador.GravacioIniciada += EnIniciarGravacio;
        jugador.GravacioAcabada += EnAcabarGravacio;
        motorJugador.Aixafat += EnMorirJugador;
        ExitDoor.JugadorHaSortit += EnSortir;
    }

    private void OnDisable()
    {
        jugador.GravacioIniciada -= EnIniciarGravacio;
        jugador.GravacioAcabada -= EnAcabarGravacio;
        motorJugador.Aixafat -= EnMorirJugador;
        // Molt important amb events static: l'event sobreviu a l'escena. Si no ens desubscrivim,
        // en el nivell següent cridaria un LevelManager que ja no existeix
        ExitDoor.JugadorHaSortit -= EnSortir;
    }

    void Start()
    {
        posicioInicialJugador = jugador.transform.position;

        plataformes = FindObjectsByType<CloneSpawnPlatform>();

        // Busquem tots els scripts de l'escena i ens quedem els que implementen IResettable
        reiniciables = FindObjectsByType<MonoBehaviour>()
            .OfType<IResettable>()
            .ToArray();
    }

    void Update()
    {
        // Provisional, fins que hi hagi un menú de pausa: l'acció Pausa (Escape o Start) torna al menú
        if (pausa.WasPressedThisFrame())
        {
            SceneManager.LoadScene(Progres.EscenaMenu);
        }
    }

    private void EnIniciarGravacio(CloneSpawnPlatform plataforma)
    {
        // Reinicia el mon
        ReiniciarMon();

        // El clon antic s'amaga mentre es grava el nou (si el jugador mor, torna a aparèixer)
        plataforma.AmagarClon();

        foreach (CloneSpawnPlatform p in plataformes)
        {
            if (p.Clon != null && p.Clon.gameObject.activeSelf)
            {
                p.Clon.Reproduir();
            }
        }
    }

    private void EnAcabarGravacio(CloneSpawnPlatform plataforma, Recording gravacio)
    {
        plataforma.GuardarGravacio(gravacio);
        ReiniciarNivell();
    }

    private void EnMorirJugador()
    {
        Debug.Log("El jugador ha mort");
        jugador.Cancelar();
        ReiniciarNivell();
    }

    private void EnSortir()
    {
        if (sortint) return; // per si el trigger avisa dues vegades
        sortint = true;

        // Si estava gravant, la gravació no serveix per a res: el nivell s'ha acabat
        jugador.Cancelar();
        // El jugador "entra" per la porta: desapareix i deixa de rebre controls
        jugador.gameObject.SetActive(false);

        StartCoroutine(CarregarSeguentNivell());
    }

    // Una corrutina és un mètode que es pot aturar a mig fer (yield) i continuar més tard,
    // aquí per esperar uns segons sense bloquejar el joc
    private IEnumerator CarregarSeguentNivell()
    {
        yield return new WaitForSeconds(esperaSortida);

        int actual = SceneManager.GetActiveScene().buildIndex;
        if (actual < 0)
        {
            Debug.LogError("Aquesta escena no és a la llista d'escenes (File > Build Profiles > Scene List). Afegeix-la-hi.");
            yield break;
        }

        int seguent = actual + 1;
        if (seguent >= SceneManager.sceneCountInBuildSettings)
        {
            // No hi ha més nivells: tornem al menú
            Debug.Log("Últim nivell superat!");
            SceneManager.LoadScene(Progres.EscenaMenu);
            yield break;
        }

        // Es desa abans de carregar
        Progres.Desbloquejar(seguent);
        SceneManager.LoadScene(seguent);
    }

    // Tot a l'estat inicial: món, clons esperant (també els que han mort) i jugador a l'inici
    private void ReiniciarNivell()
    {
        ReiniciarMon();

        foreach (CloneSpawnPlatform p in plataformes)
        {
            if (p.Clon != null)
            {
                p.Clon.Esperar();
            }
        }

        motorJugador.Teletransportar(posicioInicialJugador, Vector2.zero);
        solidesaJugador.Reiniciar();
    }

    private void ReiniciarMon()
    {
        foreach (IResettable r in reiniciables)
        {
            r.Reiniciar();
        }
    }
}
