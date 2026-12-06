using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menú de pausa dels nivells. L'acció Pausa (Escape / Start) l'obre i el tanca.
//
// Para el joc: Time.timeScale = 0. i tota la física, el moviment i les gravacions es queden congelades.
// exactament al mateix tic, i en reprendre tot continua igual.

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panell;     // el que es mostra en pausa (fons + finestres)
    [SerializeField] private GameObject primerBoto; // seleccionat en obrir, per al teclat i el comandament

    [Header("Finestra d'opcions (volums)")]
    [SerializeField] private GameObject finestra;          // la finestra principal de la pausa
    [SerializeField] private GameObject finestraOpcions;   // la que s'obre amb el botó "Opcions"
    [SerializeField] private GameObject primerBotoOpcions; // seleccionat en obrir les opcions (el primer slider)

    // El botó que hi havia seleccionat en obrir les opcions, per tornar-hi en tancar-les
    private GameObject seleccioAbansOpcions;

    private bool OpcionsObertes => finestraOpcions != null && finestraOpcions.activeSelf;

    public static bool Pausat { get; private set; }

    // Les accions de joc es desactiven en pausa. Si no, el botó A del comandament que funciona tant com per acceptar i saltar, faria saltar tambe al personatge.
    private static readonly string[] AccionsJoc = { "Jugador/Moure", "Jugador/Saltar", "Jugador/Gravar" };

    private InputAction pausa;
    private InputAction cancelar;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarStatic()
    {
        Pausat = false;
    }

    void Awake()
    {
        pausa = InputSystem.actions.FindAction("Jugador/Pausa", true);
        cancelar = InputSystem.actions.FindAction("UI/Cancel", true); // Escape o B: també surt de la pausa
        panell.SetActive(false);
    }

    void Update()
    {
        // Escape és alhora Pausa i Cancel: el mateix frame arriben les dues. Per això es miren juntes
        // i només es fa una cosa. Si no, obriria i tancaria la pausa (o tancaria les opcions i la pausa) de cop
        bool enrere = pausa.WasPressedThisFrame() || (Pausat && cancelar.WasPressedThisFrame());
        if (!enrere) return;

        if (!Pausat) Pausar();
        else if (OpcionsObertes) TancarOpcions(); // des de les opcions, un pas enrere: a la finestra de pausa
        else Reprendre();
    }

    void OnDisable()
    {
        if (Pausat) RestaurarJoc();
    }

    public void Pausar()
    {
        Pausat = true;
        Time.timeScale = 0f;
        ActivarAccionsJoc(false);
        panell.SetActive(true);
        MostrarFinestra(opcions: false);
        Seleccionar(primerBoto);
    }

    // ---- Botons (On Click) ----

    // Botó "Continuar"
    public void Reprendre()
    {
        RestaurarJoc();
        panell.SetActive(false);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    // Botó "Opcions"
    public void ObrirOpcions()
    {
        if (EventSystem.current != null) seleccioAbansOpcions = EventSystem.current.currentSelectedGameObject;
        MostrarFinestra(opcions: true);
        Seleccionar(primerBotoOpcions);
    }

    // Botó "Tornar" de la finestra d'opcions (i Escape / B mentre és oberta)
    public void TancarOpcions()
    {
        MostrarFinestra(opcions: false);
        Seleccionar(seleccioAbansOpcions != null ? seleccioAbansOpcions : primerBoto);
    }

    // Botó "Reiniciar nivell": torna a carregar l'escena, així que també s'esborren tots els clons
      public void ReiniciarNivell()
    {
        Reprendre();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Botó "Menú principal"
    public void TornarAlMenu()
    {
        Reprendre();
        SceneManager.LoadScene(Progres.EscenaMenu);
    }

    private void MostrarFinestra(bool opcions)
    {
        if (finestra != null) finestra.SetActive(!opcions);
        if (finestraOpcions != null) finestraOpcions.SetActive(opcions);
    }

    private static void Seleccionar(GameObject objecte)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(objecte);
    }

    private static void RestaurarJoc()
    {
        Pausat = false;
        Time.timeScale = 1f;
        ActivarAccionsJoc(true);
    }

    private static void ActivarAccionsJoc(bool activar)
    {
        foreach (string nom in AccionsJoc)
        {
            InputAction accio = InputSystem.actions.FindAction(nom, true);
            if (activar) accio.Enable();
            else accio.Disable();
        }
    }
}
