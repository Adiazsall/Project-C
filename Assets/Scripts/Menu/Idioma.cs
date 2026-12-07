using System.Collections.Generic;
using UnityEngine;

// Idioma del joc. Llegeix les traduccions d'un fitxer de text (Assets/Resources/Traduccions.csv)
public static class Idioma
{
    const string NomFitxer = "Traduccions";
    const string ClauPrefs = "Idioma";

    public static event System.Action Canviat;

    private static string[] codis;                       // { "ca", "es", "en" }
    private static Dictionary<string, string[]> textos;  // "menu.jugar" → { "Jugar", "Jugar", "Play" }
    private static int actual = -1;                      // posició a codis

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        codis = null;
        textos = null;
        actual = -1;
        Canviat = null;
    }

    // ---- Consultar ----

    public static int Actual { get { Carregar(); return actual; } }
    public static string Codi => Carregar() ? codis[actual] : "";

    // Torna el text de la clau en l'idioma actual. Si no existeix, torna "#clau"
    // perquè a la pantalla es vegi de seguida quin text falta
    public static string T(string clau)
    {
        return Buscar(clau, out string text) ? text : "#" + clau;
    }

    // Com T, però diu si l'ha trobat (per als noms de tecles: si no hi és, es fa servir el de l'Input System)
    public static bool Buscar(string clau, out string text)
    {
        text = null;
        if (!Carregar() || !textos.TryGetValue(clau, out string[] fila)) return false;

        text = fila[actual];
        // Si aquest idioma encara no té la traducció, fem servir la de la primera columna
        if (text == "") text = fila[0];
        return true;
    }

    // ---- Canviar ----

    public static void Canviar(int index)
    {
        if (!Carregar()) return;

        actual = (index % codis.Length + codis.Length) % codis.Length;
        PlayerPrefs.SetString(ClauPrefs, codis[actual]);
        PlayerPrefs.Save();

        Canviat?.Invoke();
    }

    public static void Seguent() => Canviar(Actual + 1);
    public static void Anterior() => Canviar(Actual - 1);

    // ---- Carregar el fitxer ----

    // Es crida a l'inici de tot el que consulta: la primera vegada llegeix el fitxer, la resta no fa res.
    // Torna false si el fitxer no hi és
    private static bool Carregar()
    {
        if (textos != null) return true;

        TextAsset fitxer = Resources.Load<TextAsset>(NomFitxer);
        if (fitxer == null)
        {
            Debug.LogError("No s'ha trobat Assets/Resources/" + NomFitxer + ".csv!");
            return false;
        }

        textos = new Dictionary<string, string[]>();
        codis = null;

        foreach (string liniaCrua in fitxer.text.Split('\n'))
        {
            string linia = liniaCrua.Trim();                         // treu espais i el \r de Windows
            string[] parts = linia.Split(';');
            for (int i = 0; i < parts.Length; i++) parts[i] = NetejarCella(parts[i]);

            // Línies buides i comentaris. Es mira la primera cel·la (i no la línia sencera) perquè els
            // fulls de càlcul desen les línies buides com ";;;" i posen cometes a alguns comentaris
            if (parts[0] == "" || parts[0].StartsWith("#")) continue;

            if (codis == null)
            {
                // La primera fila: "clau;ca;es;en" → ens quedem amb els codis
                codis = new string[parts.Length - 1];
                for (int i = 0; i < codis.Length; i++) codis[i] = parts[i + 1];
                continue;
            }

            string[] fila = new string[codis.Length];
            for (int i = 0; i < codis.Length; i++)
            {
                // Si a la fila hi falten columnes, queden buides (i es farà servir la primera)
                // "\n" escrit al fitxer → salt de línia de veritat
                fila[i] = i + 1 < parts.Length ? parts[i + 1].Replace("\\n", "\n") : "";
            }

            string clau = parts[0];
            if (textos.ContainsKey(clau)) Debug.LogWarning("Clau repetida a les traduccions: " + clau);
            textos[clau] = fila;
        }

        if (codis == null || codis.Length == 0)
        {
            Debug.LogError("El fitxer de traduccions no té la fila d'idiomes (clau;ca;es;en)");
            textos = null;
            return false;
        }

        actual = System.Array.IndexOf(codis, PlayerPrefs.GetString(ClauPrefs, IdiomaDelSistema()));
        if (actual < 0) actual = System.Array.IndexOf(codis, "en");
        if (actual < 0) actual = 0;
        return true;
    }

    // Els fulls de càlcul (LibreOffice, Excel) posen entre cometes les cel·les que contenen cometes, i les cometes de dins les dupliquen: "Diu ""hola""" → Diu "hola"
    private static string NetejarCella(string cella)
    {
        cella = cella.Trim();
        if (cella.Length >= 2 && cella.StartsWith("\"") && cella.EndsWith("\""))
            cella = cella.Substring(1, cella.Length - 2).Replace("\"\"", "\"");
        return cella;
    }

    // La primera vegada que s'obre el joc (encara no hi ha res desat), es fa servier l'idioma de l'ordinador, si no existeix aquest idioma en el joc es fa servir la opcio per defecte (English) 
    private static string IdiomaDelSistema()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Catalan: return "ca";
            case SystemLanguage.Spanish: return "es";
            default: return "en";
        }
    }
}
