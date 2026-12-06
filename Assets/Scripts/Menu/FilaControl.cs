using TMPro;
using UnityEngine;

// Una fila de la pantalla de controls: nom de l'acció | tecla del teclat | botó del comandament
public class FilaControl : MonoBehaviour
{
    [SerializeField] private TMP_Text titol;
    [SerializeField] private RebindButton teclat;
    [SerializeField] private RebindButton comandament;

    public RebindButton Teclat => teclat;

    // clauNom: la clau de traducció del títol ("controls.saltar")
    public void Configurar(string clauNom, string accio, string part)
    {
        // El títol es tradueix com qualsevol altre text: amb un TextTraduit. Si el prefab no en té, l'afegim
        if (!titol.TryGetComponent(out TextTraduit traduit))
        {
            traduit = titol.gameObject.AddComponent<TextTraduit>();
        }
        traduit.Clau = clauNom;

        teclat.Configurar(accio, part, "Keyboard&Mouse");
        comandament.Configurar(accio, part, "Gamepad");
    }

    public void Actualitzar()
    {
        teclat.Actualitzar();
        comandament.Actualitzar();
    }
}
