using UnityEngine;

// Recorda fins a quin nivell ha arribat el jugador, entre partides.
// Fem servir el número d'escena de la llista de Build Profiles: 0 és el menú, 1 el primer nivell, 2 el segon...
// És una classe static: no va a cap GameObject, s'hi accedeix des de qualsevol lloc amb Progres.Alguna cosa
public static class Progres
{
    public const int EscenaMenu = 0;
    public const int PrimerNivell = 1;

    // PlayerPrefs guarda valors petits (int, float, string) al disc amb un nom com a clau.
    // Sobreviu quan tanques el joc. A Windows es desa al registre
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

    // Per provar: torna a deixar només el primer nivell obert
    public static void Esborrar()
    {
        PlayerPrefs.DeleteKey(Clau);
        PlayerPrefs.Save();
    }
}
