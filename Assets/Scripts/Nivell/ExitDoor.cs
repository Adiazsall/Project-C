using UnityEngine;

// Porta de sortida: quan el jugador hi entra, s'ha superat el nivell.
[RequireComponent(typeof(Collider2D))]
public class ExitDoor : MonoBehaviour
{
   public static event System.Action JugadorHaSortit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Només compta el jugador
        if (other.GetComponent<PlayerController>() != null)
        {
            JugadorHaSortit?.Invoke();
        }
    }
}
