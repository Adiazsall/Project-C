using UnityEngine;
using UnityEngine.Audio;

using UnityEngine.InputSystem;

// Opcions del joc: es desen amb PlayerPrefs (com el Progres) i s'apliquen a tot el joc.
public static class Configuracio
{
    const string ClauPantallaCompleta = "PantallaCompleta";
    const string ClauVolumMusica = "VolumMusica";
    const string ClauVolumEfectes = "VolumEfectes";
    const string ClauMultipleFinestra = "MultipleFinestra";

    // Mida base dels nivells. La finestra sempre és un múltiple exacte d'aquesta mida, així la Pixel Perfect Camera hi encaixa sense vores
    const int AmpleBase = 640;
    const int AltBase = 360;

    const string NomMixer = "MixerPrincipal";
    private static AudioMixer mixer;

    // ---- Valors (llegir i desar) ----

    public static bool PantallaCompleta
    {
        get => PlayerPrefs.GetInt(ClauPantallaCompleta, 1) == 1; // per defecte, pantalla completa
        set { PlayerPrefs.SetInt(ClauPantallaCompleta, value ? 1 : 0); AplicarPantalla(); }
    }

    // Volums de 0 (silenci) a 1 (màxim)
    public static float VolumMusica
    {
        get => PlayerPrefs.GetFloat(ClauVolumMusica, 0.8f);
        set { PlayerPrefs.SetFloat(ClauVolumMusica, value); AplicarVolums(); }
    }

    public static float VolumEfectes
    {
        get => PlayerPrefs.GetFloat(ClauVolumEfectes, 0.8f);
        set { PlayerPrefs.SetFloat(ClauVolumEfectes, value); AplicarVolums(); }
    }

    // Mida de la finestra (quan no és pantalla completa), com a múltiple de 640×360: 2 → 1280×720, 3 → 1920×1080...
        public static int MultipleFinestra
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(ClauMultipleFinestra, MultipleMaxim()), 1, MultipleMaxim());
        set { PlayerPrefs.SetInt(ClauMultipleFinestra, value); AplicarPantalla(); }
    }

    public static string TextMidaFinestra => (AmpleBase * MultipleFinestra) + " × " + (AltBase * MultipleFinestra);

    // Passa a la mida següent; després de la més gran torna a la més petita
    public static void SeguentMidaFinestra()
    {
        int minim = Mathf.Min(2, MultipleMaxim()); // 640×360 és massa petit, només s'ofereix si el monitor no admet res més
        int seguent = MultipleFinestra + 1;
        MultipleFinestra = seguent > MultipleMaxim() ? minim : seguent;
    }

    private static int MultipleMaxim()
    {
        DisplayInfo monitor = Screen.mainWindowDisplayInfo;
        int maxim = 1;
        while (AmpleBase * (maxim + 1) < monitor.width && AltBase * (maxim + 1) < monitor.height)
            maxim++;
        return maxim;
    }

    // Desa. Es crida en sortir de la pantalla d'opcions
    public static void Desar()
    {
        PlayerPrefs.Save();
    }

    // ---- Aplicar ----

    // Ho crida el menú principal en arrencar, perquè el joc comenci amb les opcions desades
    public static void AplicarTot()
    {
        AplicarPantalla();
        AplicarVolums();
        CarregarControls();
    }

    // ---- Controls ----
    // Els canvis de tecla no modifiquen l'asset d'accions: són substitucions que l'Input System aplica a sobre. Es poden convertir en text (JSON) i desar-se com qualsevol altra opció

    const string ClauControls = "Controls";

    public static void DesarControls()
    {
        string json = InputSystem.actions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(ClauControls, json);
        PlayerPrefs.Save();
    }

    private static void CarregarControls()
    {
        string json = PlayerPrefs.GetString(ClauControls, "");
        if (json != "")
        {
            InputSystem.actions.LoadBindingOverridesFromJson(json);
        }
    }

    // Restableix els controls a les opcions per defecte
    public static void RestablirControls()
    {
        InputSystem.actions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(ClauControls);
        PlayerPrefs.Save();
    }

    private static void AplicarPantalla()
    {
        if (PantallaCompleta)
        {
            // FullScreenWindow: pantalla completa "sense vores", a la resolució nativa del monitor. Si no és un múltiple exacte, les parets gruixudes dels nivells omplen el que sobra
            DisplayInfo monitor = Screen.mainWindowDisplayInfo;
            Screen.SetResolution(monitor.width, monitor.height, FullScreenMode.FullScreenWindow);
        }
        else
        {
            int m = MultipleFinestra;
            Screen.SetResolution(AmpleBase * m, AltBase * m, FullScreenMode.Windowed);
        }
    }

    private static void AplicarVolums()
    {
        if (mixer == null)
        {
            mixer = Resources.Load<AudioMixer>(NomMixer);
            if (mixer == null)
            {
                Debug.LogWarning("No s'han trobat Assets/Resources/" + NomMixer + "!");
                return;
            }
        }

        mixer.SetFloat(ClauVolumMusica, ADecibels(VolumMusica));
        mixer.SetFloat(ClauVolumEfectes, ADecibels(VolumEfectes));
    }

    // El mixer treballa en decibels, i l'oïda percep el volum de forma logarítmica:
    // 1 → 0 dB (volum original), 0,5 → -6 dB, 0,1 → -20 dB. A 0 el logaritme seria -infinit,
    // per això posem un mínim de 0,0001 (-80 dB, que és silenci a efectes pràctics)
    private static float ADecibels(float volum)
    {
        return Mathf.Log10(Mathf.Max(volum, 0.0001f)) * 20f;
    }
}
