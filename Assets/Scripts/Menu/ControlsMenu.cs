using UnityEngine;
using UnityEngine.EventSystems;

// Pantalla de controls: crea una fila per cada acció que es pot reassignar.
// Va al panell de controls (com el LevelSelect, les files es creen soles a partir d'un prefab)
public class ControlsMenu : MonoBehaviour
{
    [SerializeField] private FilaControl prefabFila;
    [SerializeField] private Transform contenidor;

    // Les files que es mostren: (clau de traducció del nom, acció, part del composite).
    // Moure té dues files perquè al teclat són dues tecles (esquerra i dreta).
    // L'stick del comandament no hi surt: és un eix, no es "prem", i no té sentit canviar-lo
    private static readonly (string nom, string accio, string part)[] Files =
    {
        ("controls.esquerra", "Jugador/Moure", "negative"),
        ("controls.dreta",    "Jugador/Moure", "positive"),
        ("controls.saltar",   "Jugador/Saltar", ""),
        ("controls.gravar",   "Jugador/Gravar", ""),
        ("controls.pausa",    "Jugador/Pausa", ""),
    };

    private FilaControl[] files;

    void OnEnable()
    {
        if (files == null)
        {
            files = new FilaControl[Files.Length];
            for (int i = 0; i < Files.Length; i++)
            {
                files[i] = Instantiate(prefabFila, contenidor);
                files[i].Configurar(Files[i].nom, Files[i].accio, Files[i].part);
            }
        }

        // Cada cop que s'obre, per si les tecles han canviat (per exemple, carregades en arrencar)
        foreach (FilaControl fila in files)
        {
            fila.Actualitzar();
        }

        // Com el LevelSelect: els botons es creen en marxa, així que el panell tria el seu primer botó
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(files[0].Teclat.gameObject);
        }
    }

    // En sortir del panell, es desen els canvis
    void OnDisable()
    {
        Configuracio.DesarControls();
    }

    // Botó "Restablir": torna totes les tecles a les per defecte
    public void Restablir()
    {
        Configuracio.RestablirControls();
        foreach (FilaControl fila in files)
        {
            fila.Actualitzar();
        }
    }
}
