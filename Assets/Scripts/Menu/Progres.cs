using UnityEngine;

// Recorda fins a quin nivell ha arribat el jugador, entre partides.

public static class Progres
{
    public const int EscenaMenu = 0;
    public const int PrimerNivell = 1;

    // PlayerPrefs guarda valors petits (int, float, string) al disc amb un nom com a clau.
    // Es queda desat quan es tanca el joc.
    const string Clau = "NivellDesbloquejat";

    // El nivell més alt que es pot jugar. Si no hi ha res desat, el primer
    public static int NivellDesbloquejat => PlayerPrefs.GetInt(Clau, PrimerNivell);

    // Només puja, mai baixa: tornar a jugar un nivell antic no ha de tornar a bloquejar els següents
    public static void Desbloquejar(int nivell)
    {
        if (nivell > NivellDesbloquejat)
        {
            PlayerPrefs.SetInt(Clau, nivell);
            PlayerPrefs.Save();
        }
    }

    // Nomes testeig: reset progres
    public static void Esborrar()
    {
        PlayerPrefs.DeleteKey(Clau);
        PlayerPrefs.Save();
    }
}
