using UnityEngine;

// Pantalla d'opcions: connecta els controls de la UI (toggle i sliders) amb la Configuracio.
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Toggle pantallaCompleta;
    [SerializeField] private UnityEngine.UI.Slider volumMusica;
    [SerializeField] private UnityEngine.UI.Slider volumEfectes;

    [Header("Mida de la finestra")]
    [SerializeField] private UnityEngine.UI.Button botoMidaFinestra;
    [SerializeField] private TMPro.TMP_Text textMidaFinestra; // NO ha de tenir TextTraduit: mostra números, no una clau

    void Awake()
    {
        // Quan l'usuari canvia una opcio, es desa el valor nou (i s'aplica a l'instant).
        if (pantallaCompleta != null)
            pantallaCompleta.onValueChanged.AddListener(valor =>
            {
                Configuracio.PantallaCompleta = valor;
                ActualitzarMidaFinestra(); // en pantalla completa el botó de mida queda desactivat
            });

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
        ActualitzarMidaFinestra();
    }

    // Botó de mida de la finestra (On Click)
    public void SeguentMidaFinestra()
    {
        Configuracio.SeguentMidaFinestra();
        ActualitzarMidaFinestra();
    }

    private void ActualitzarMidaFinestra()
    {
        if (textMidaFinestra != null) textMidaFinestra.text = Configuracio.TextMidaFinestra;
        // La mida només té sentit en mode finestra
        if (botoMidaFinestra != null) botoMidaFinestra.interactable = !Configuracio.PantallaCompleta;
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
