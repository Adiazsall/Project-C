using UnityEngine;

// Pantalla d'opcions: connecta els controls de la UI (toggle i sliders) amb la Configuracio.
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Toggle pantallaCompleta;
    [SerializeField] private UnityEngine.UI.Slider volumMusica;
    [SerializeField] private UnityEngine.UI.Slider volumEfectes;

    void Awake()
    {
        // Quan l'usuari canvia una opcio, es desa el valor nou (i s'aplica a l'instant).
        if (pantallaCompleta != null)
            pantallaCompleta.onValueChanged.AddListener(valor => Configuracio.PantallaCompleta = valor);

        if (volumMusica != null)
            volumMusica.onValueChanged.AddListener(valor => Configuracio.VolumMusica = valor / volumMusica.maxValue);

        if (volumEfectes != null)
            volumEfectes.onValueChanged.AddListener(valor => Configuracio.VolumEfectes = valor / volumEfectes.maxValue);
    }

    // Cada cop que s'obre el panell, els controls mostren els valors desats.
    void OnEnable()
    {
        if (pantallaCompleta != null) pantallaCompleta.SetIsOnWithoutNotify(Configuracio.PantallaCompleta);
        if (volumMusica != null) volumMusica.SetValueWithoutNotify(Configuracio.VolumMusica * volumMusica.maxValue);
        if (volumEfectes != null) volumEfectes.SetValueWithoutNotify(Configuracio.VolumEfectes * volumEfectes.maxValue);
    }

    // Botó d'idioma (On Click). Passa al següent idioma de la llista i torna a començar en arribar al final.
    public void SeguentIdioma()
    {
        Idioma.Seguent();
    }

    // En sortir del panell, es desa
    void OnDisable()
    {
        Configuracio.Desar();
    }
}
