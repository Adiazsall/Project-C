using UnityEngine;
using UnityEngine.InputSystem;

// Font d'entrades del jugador: llegeix les accions del jugador i les passa al CharacterMotor.
// No sap quines tecles o botons hi ha darrere: això es defineix a l'asset d'Input Actions
// (Assets/Settings/InputSystem_Actions, mapa "Jugador") i es podrà canviar des de les opcions
[RequireComponent(typeof(CharacterMotor), typeof(Recorder))]
public class PlayerController : MonoBehaviour, IInputSource
{
    private InputAction moure;
    private InputAction saltar;
    private InputAction gravar;

    private Recorder recorder;

    // El salt es prem en un frame (Update) però es fa servir al següent tic de física (FixedUpdate).
    // Ho guardem aquí perquè no es perdi si aquell frame no hi ha hagut cap FixedUpdate.
    private bool saltPendent;

    void Awake()
    {
        recorder = GetComponent<Recorder>();

        // InputSystem.actions és l'asset d'accions del projecte (Project Settings > Input System Package).
        // Unity l'activa sol en arrencar. Busquem les accions pel nom "Mapa/Acció";
        // el true fa que, si no la troba (nom mal escrit), surti un error clar en lloc d'un null
        moure = InputSystem.actions.FindAction("Jugador/Moure", true);
        saltar = InputSystem.actions.FindAction("Jugador/Saltar", true);
        gravar = InputSystem.actions.FindAction("Jugador/Gravar", true);
    }

    void Update()
    {
        // WasPressedThisFrame: només el frame en què es prem, no mentre es manté
        if (saltar.WasPressedThisFrame())
        {
            saltPendent = true;
        }

        if (gravar.WasPressedThisFrame())
        {
            recorder.Alternar();
        }
    }

    public InputFrame SeguentFrame()
    {
        InputFrame frame = new InputFrame
        {
            // -1 esquerra, 1 dreta. Amb l'stick pot ser un valor entremig (caminar a poc a poc);
            // es grava tal qual, així que el clon el reprodueix igual
            moviment = moure.ReadValue<float>(),
            salt = saltPendent
        };
        saltPendent = false;
        return frame;
    }
}
