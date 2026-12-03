using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// Un botó que mostra la tecla (o botó del comandament) d'una acció i permet canviar-la:
// el cliques, prems la tecla nova i queda assignada. Escape cancel·la.
// No es configura a l'Inspector: el ControlsMenu crida Configurar quan crea cada fila
[RequireComponent(typeof(UnityEngine.UI.Button))]
public class RebindButton : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private InputAction accio;
    private int index;        // quin binding de l'acció (una acció en té diversos: teclat, comandament...)
    private string dispositiu; // "<Keyboard>" o "<Gamepad>": només s'accepten tecles d'aquest dispositiu
    private InputActionRebindingExtensions.RebindingOperation operacio;

    // nomAccio: "Jugador/Saltar". part: "negative"/"positive" per a les dues meitats de Moure, o "" si no en té.
    // grup: l'esquema de control de l'asset ("Keyboard&Mouse" o "Gamepad")
    public void Configurar(string nomAccio, string part, string grup)
    {
        accio = InputSystem.actions.FindAction(nomAccio, true);
        dispositiu = grup == "Gamepad" ? "<Gamepad>" : "<Keyboard>";
        index = BuscarBinding(part, grup);

        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => StartCoroutine(Canviar()));
        Actualitzar();
    }

    // Recorre els bindings de l'acció i torna el número del que volem
    private int BuscarBinding(string part, string grup)
    {
        for (int i = 0; i < accio.bindings.Count; i++)
        {
            InputBinding b = accio.bindings[i];

            // groups pot tenir diversos esquemes separats per ";" (p. ex. ";Gamepad")
            if (b.groups == null || !b.groups.Contains(grup)) continue;

            // Si busquem una part (esquerra/dreta), ha de ser aquesta part d'un composite.
            // Si no, ha de ser un binding normal, no una part
            if (part != "" && b.isPartOfComposite && b.name == part) return i;
            if (part == "" && !b.isPartOfComposite) return i;
        }

        Debug.LogError("No hi ha cap binding de " + accio.name + " " + part + " per a " + grup);
        return -1;
    }

    // Escriu al botó el nom de la tecla actual ("Up Arrow", "A"...)
    public void Actualitzar()
    {
        if (index < 0) return;
        text.text = accio.GetBindingDisplayString(index);
    }

    // Una corrutina perquè ha d'esperar: primer que es deixi anar la tecla que ha clicat el botó
    // (Enter o A). Si no, l'agafaria com a tecla nova a l'instant
    private IEnumerator Canviar()
    {
        if (index < 0 || operacio != null) yield break;

        text.text = "...";

        // Desactivem la navegació de la UI: si no, prémer una fletxa per assignar-la també
        // mouria la selecció a un altre botó. Guardem la referència: un EventSystem desactivat ja no és "current"
        EventSystem eventSystem = EventSystem.current;
        eventSystem.enabled = false;

        yield return new WaitUntil(() => !AlgunBotoPremut());

        // Recordem el que hi havia per poder-ho desfer si la tecla nova ja la fa servir una altra acció
        string anterior = accio.bindings[index].overridePath;

        // Una acció s'ha de desactivar mentre es canvia
        accio.Disable();

        operacio = accio.PerformInteractiveRebinding(index)
            .WithControlsHavingToMatchPath(dispositiu) // només tecles del dispositiu d'aquesta columna
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)               // per si la tecla toca dos controls alhora
            .OnComplete(op =>
            {
                if (EnConflicte())
                {
                    // Ja la fa servir una altra acció: tornem a la tecla d'abans
                    if (anterior == null) accio.RemoveBindingOverride(index);
                    else accio.ApplyBindingOverride(index, anterior);
                    Debug.Log("Aquesta tecla ja s'utilitza per a una altra acció");
                }
                Acabar(eventSystem);
            })
            .OnCancel(op => Acabar(eventSystem))
            .Start();
    }

    private void Acabar(EventSystem eventSystem)
    {
        // Les operacions de canvi reserven memòria que s'ha d'alliberar a mà
        operacio.Dispose();
        operacio = null;

        accio.Enable();
        Actualitzar();

        eventSystem.enabled = true;
        eventSystem.SetSelectedGameObject(gameObject);
    }

    // La tecla nova coincideix amb la d'alguna altra acció del mateix mapa?
    private bool EnConflicte()
    {
        string nova = accio.bindings[index].effectivePath; // effectivePath: la tecla amb l'override aplicat

        foreach (InputAction altra in accio.actionMap.actions)
        {
            for (int i = 0; i < altra.bindings.Count; i++)
            {
                if (altra == accio && i == index) continue;   // ell mateix
                if (altra.bindings[i].isComposite) continue;   // la "capçalera" d'un composite no és cap tecla
                if (altra.bindings[i].effectivePath == nova) return true;
            }
        }
        return false;
    }

    private static bool AlgunBotoPremut()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.isPressed) return true;

        if (Gamepad.current != null)
        {
            foreach (InputControl control in Gamepad.current.allControls)
            {
                if (control is ButtonControl boto && boto.isPressed) return true;
            }
        }
        return false;
    }

    // Si es tanca el menú a mig canvi, alliberem l'operació
    void OnDisable()
    {
        if (operacio != null)
        {
            operacio.Cancel();
        }
    }
}
