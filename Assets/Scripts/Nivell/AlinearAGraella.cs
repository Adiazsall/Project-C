using UnityEngine;

// Només a l'editor: quan mous l'objecte per l'escena, l'enganxa a la graella del tilemap
// de manera que la cantonada inferior esquerra del dibuix caigui sobre la cantonada d'una cel·la.
// Així funciona igual sigui quin sigui el pivot o la mida del sprite (botó 24x6, plataforma 96x12...)
[ExecuteAlways]
[DisallowMultipleComponent]
public class AlinearAGraella : MonoBehaviour
{
    public float midaCella = 1f; // ha de coincidir amb el Cell Size del Grid

#if UNITY_EDITOR
    void Update()
    {
        // En joc no: les portes i plataformes s'han de poder moure lliurement
        if (Application.isPlaying) return;

        // hasChanged es posa a true cada cop que algú toca el transform (arrossegar, escriure a l'Inspector...)
        if (!transform.hasChanged) return;
        transform.hasChanged = false;

        Alinear();
    }
#endif

    public void Alinear()
    {
        // Distància des de la posició de l'objecte (el pivot) fins a la cantonada inferior esquerra del dibuix
        Vector3 finsCantonada = Vector3.zero;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            finsCantonada = Vector3.Scale(sr.sprite.bounds.min, transform.lossyScale);
        }

        // Arrodonim la cantonada a la cel·la més propera i hi tornem a sumar la distància
        Vector3 cantonada = transform.position + finsCantonada;
        cantonada.x = Mathf.Round(cantonada.x / midaCella) * midaCella;
        cantonada.y = Mathf.Round(cantonada.y / midaCella) * midaCella;

        Vector3 nova = cantonada - finsCantonada;
        nova.z = transform.position.z;

        if (nova != transform.position)
        {
            transform.position = nova;
        }
    }
}
