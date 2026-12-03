using UnityEngine;

// Pantalla d'opcions: connecta els controls de la UI (toggle i sliders) amb la Configuracio.
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Toggle pantallaCompleta;
    [SerializeField] private UnityEngine.UI.Slider volumMusica;
    [SerializeField] private UnityEngine.UI.Slider volumEfectes;

    void Awake()
    {
        // Quan l'usuari canvia un control, es desa el valor nou (i s'aplica a l'instant).
        pantallaCompleta.onValueChanged.AddListener(valor => Configuracio.PantallaCompleta = valor);
        
        volumMusica.onValueChanged.AddListener(valor => Configuracio.VolumMusica = valor / volumMusica.maxValue);
        volumEfectes.onValueChanged.AddListener(valor => Configuracio.VolumEfectes = valor / volumEfectes.maxValue);
    }

    // Cada cop que s'obre el panell, els controls mostren els valors desats.
    void OnEnable()
    {
        pantallaCompleta.SetIsOnWithoutNotify(Configuracio.PantallaCompleta);
       
        volumMusica.SetValueWithoutNotify(Configuracio.VolumMusica * volumMusica.maxValue);
        volumEfectes.SetValueWithoutNotify(Configuracio.VolumEfectes * volumEfectes.maxValue);
    }

    // En sortir del panell, es desa
    void OnDisable()
    {
        Configuracio.Desar();
    }
}
