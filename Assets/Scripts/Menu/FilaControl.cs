using TMPro;
using UnityEngine;

// Una fila de la pantalla de controls: nom de l'acció | tecla del teclat | botó del comandament
public class FilaControl : MonoBehaviour
{
    [SerializeField] private TMP_Text titol;
    [SerializeField] private RebindButton teclat;
    [SerializeField] private RebindButton comandament;

    public RebindButton Teclat => teclat;

    public void Configurar(string nom, string accio, string part)
    {
        titol.text = nom;
        teclat.Configurar(accio, part, "Keyboard&Mouse");
        comandament.Configurar(accio, part, "Gamepad");
    }

    public void Actualitzar()
    {
        teclat.Actualitzar();
        comandament.Actualitzar();
    }
}
