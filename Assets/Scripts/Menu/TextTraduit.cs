using TMPro;
using UnityEngine;

// El text que hi hagi escrit al component de text es substitueix per la traducció, i es torna a escriure sol cada cop que es canvia d'idioma.
[DisallowMultipleComponent]
public class TextTraduit : MonoBehaviour
{
    [SerializeField] private string clau;

    // Per als textos creats des de codi (els títols de la pantalla de controls)
    public string Clau
    {
        get => clau;
        set { clau = value; Actualitzar(); }
    }

    void OnEnable()
    {
        Idioma.Canviat += Actualitzar;
        Actualitzar(); // per si s'ha canviat l'idioma mentre aquest text estava amagat
    }

    void OnDisable()
    {
        Idioma.Canviat -= Actualitzar;
    }

    private void Actualitzar()
    {
        if (string.IsNullOrEmpty(clau)) return;
        string text = Idioma.T(clau);

        if (TryGetComponent(out TMP_Text tmp))
        {
            tmp.text = text;
        }
        else if (TryGetComponent(out UnityEngine.UI.Text antic))
        {
            antic.text = text;
        }
    }
}
