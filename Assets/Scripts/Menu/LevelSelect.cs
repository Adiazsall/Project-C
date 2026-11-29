using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Pantalla de selecció de nivell: crea un botó per cada nivell de la llista d'escenes
// (tots menys el menú) i desactiva els que encara no s'han desbloquejat.
// Va al panell de nivells. Els botons es creen sols: no cal tornar a tocar res quan afegeixes un nivell
public class LevelSelect : MonoBehaviour
{
    // Un botó d'exemple (prefab) que es copia per a cada nivell
    [SerializeField] private UnityEngine.UI.Button prefabBoto;
    // On es posen els botons (l'objecte amb el Grid Layout Group, que els col·loca en graella)
    [SerializeField] private Transform contenidor;

    private UnityEngine.UI.Button[] botons;

    // OnEnable i no Start: s'executa cada cop que s'obre el panell
    void OnEnable()
    {
        if (botons == null)
        {
            CrearBotons();
        }
        ActualitzarBotons();
    }

    private void CrearBotons()
    {
        // Escenes 1, 2, 3... (la 0 és el menú)
        int nombreNivells = SceneManager.sceneCountInBuildSettings - Progres.PrimerNivell;
        botons = new UnityEngine.UI.Button[nombreNivells];

        for (int i = 0; i < nombreNivells; i++)
        {
            // Còpia local: la funció de sota (lambda) "captura" la variable, no el seu valor.
            // Si fes servir i directament, quan es cliqués qualsevol botó i ja valdria nombreNivells
            // (el valor final del bucle) i tots carregarien el mateix nivell
            int escena = Progres.PrimerNivell + i;

            UnityEngine.UI.Button boto = Instantiate(prefabBoto, contenidor);
            boto.name = "Nivell " + (i + 1);
            boto.GetComponentInChildren<TMP_Text>().text = (i + 1).ToString();

            // El mateix que l'On Click() de l'Inspector, però des de codi:
            // () => ... és una funció sense nom que s'executarà en clicar
            boto.onClick.AddListener(() => SceneManager.LoadScene(escena));

            botons[i] = boto;
        }
    }

    private void ActualitzarBotons()
    {
        int desbloquejat = Progres.NivellDesbloquejat;

        for (int i = 0; i < botons.Length; i++)
        {
            // interactable = false: el botó es veu apagat i no es pot clicar ni seleccionar amb teclat
            botons[i].interactable = Progres.PrimerNivell + i <= desbloquejat;
        }

        // Focus al primer nivell, per poder triar amb les fletxes
        if (botons.Length > 0 && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(botons[0].gameObject);
        }
    }

    // ---- Per fer proves (clic dret al component, amb el joc en marxa o no) ----

    [ContextMenu("Esborrar progrés")]
    private void EsborrarProgres()
    {
        Progres.Esborrar();
        if (botons != null) ActualitzarBotons();
    }

    [ContextMenu("Desbloquejar tots")]
    private void DesbloquejarTots()
    {
        Progres.Desbloquejar(SceneManager.sceneCountInBuildSettings - 1);
        if (botons != null) ActualitzarBotons();
    }
}
