using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menú principal. Els botons criden aquests mètodes públics (es connecten a l'On Click() de cada Button).
public class MainMenu : MonoBehaviour
{
    [Header("Panells")]
    [SerializeField] private GameObject panellPrincipal;
    [SerializeField] private GameObject panellNivells;
    [SerializeField] private GameObject panellConfiguracio;
    [SerializeField] private GameObject panellControls;

    [Header("Botó seleccionat en obrir cada panell (per jugar amb teclat)")]
    [SerializeField] private GameObject primerBotoPrincipal;
    [SerializeField] private GameObject primerBotoNivells;
    [SerializeField] private GameObject primerBotoConfiguracio;

    private InputAction cancelar;

    void Awake()
    {
        cancelar = InputSystem.actions.FindAction("UI/Cancel", true); // Escape o B
    }

    // Escape/B fa el mateix que el botó "Tornar" del panell obert
    void Update()
    {
        if (!cancelar.WasPressedThisFrame() || RebindButton.Ocupat) return;

        if (Obert(panellControls)) ObrirConfiguracio();
        else if (Obert(panellConfiguracio) || Obert(panellNivells)) MostrarPrincipal();
        // Al panell principal no fa res (sortir del joc per accident seria molest)
    }

    private static bool Obert(GameObject panell)
    {
        return panell != null && panell.activeSelf;
    }

    void Start()
    {
        Configuracio.AplicarTot();
        MostrarPrincipal();
    }

    // ---- Botons del panell principal ----

    // Continua pel nivell més alt desbloquejat
    public void Jugar()
    {
        int nivell = Progres.NivellDesbloquejat;

        // Per si s'han tret escenes de la llista i el nivell desat ja no existeix
        if (nivell >= SceneManager.sceneCountInBuildSettings)
        {
            nivell = Progres.PrimerNivell;
        }
        SceneManager.LoadScene(nivell);
    }

    public void ObrirNivells()
    {
        Mostrar(panellNivells, primerBotoNivells);
    }

    public void ObrirConfiguracio()
    {
        Mostrar(panellConfiguracio, primerBotoConfiguracio);
    }

    // Botó "Controls" del panell de configuració. 
    public void ObrirControls()
    {
        Mostrar(panellControls, null);
    }

    public void Sortir()
    {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---- Botó "Tornar" dels altres panells ----

    public void MostrarPrincipal()
    {
        Mostrar(panellPrincipal, primerBotoPrincipal);
    }

    // Activa un panell, amaga els altres i selecciona el seu primer botó
    private void Mostrar(GameObject panell, GameObject primerBoto)
    {
        if (panellPrincipal != null) panellPrincipal.SetActive(panell == panellPrincipal);
        if (panellNivells != null) panellNivells.SetActive(panell == panellNivells);
        if (panellConfiguracio != null) panellConfiguracio.SetActive(panell == panellConfiguracio);
        if (panellControls != null) panellControls.SetActive(panell == panellControls);

     
        if (EventSystem.current != null && primerBoto != null)
        {
            EventSystem.current.SetSelectedGameObject(primerBoto);
        }
    }
}
