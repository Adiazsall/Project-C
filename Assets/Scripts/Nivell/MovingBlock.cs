using UnityEngine;

// Bloc que es mou entre la seva posició inicial (A) i A + desplacament (B). Serveix per a portes i plataformes.
// Botons: va cap a B mentre els botons estan actius i torna a A quan no (una porta).
// Continu: va i torna entre A i B sense parar (una plataforma). Si té botons, només avança mentre estan actius.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MovingBlock : MonoBehaviour, IResettable
{
    public enum Mode { Botons, Continu }

    public Mode mode = Mode.Botons;

    public PressureButton[] botons;
    // Fals: n'hi ha prou amb un botó premut. Cert: calen tots alhora
    public bool calenTots = false;

    public Vector2 desplacament = new Vector2(0f, 3f); // en cel·les
    public float velocitat = 4f;                       // cel·les per segon

    public bool Actiu { get; private set; }

    private Rigidbody2D rb;
    private Vector2 posicioInicial;
    private float recorregut; // mode Continu: distància recorreguda des de l'últim reinici

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Kinematic: només la movem nosaltres. Empeny els personatges, però ells no la poden moure
        rb.bodyType = RigidbodyType2D.Kinematic;
        posicioInicial = rb.position;
    }

    void FixedUpdate()
    {
        Actiu = BotonsActius();

        // MovePosition i no transform.position: així la física sap que es mou i empeny el que toca
        rb.MovePosition(mode == Mode.Botons ? PosicioBotons() : PosicioContinu());
    }

    private Vector2 PosicioBotons()
    {
        Vector2 objectiu = Actiu ? posicioInicial + desplacament : posicioInicial;
        return Vector2.MoveTowards(rb.position, objectiu, velocitat * Time.fixedDeltaTime);
    }

    // La posició surt del recorregut i no de Time.time: després d'un reinici,
    // al tic N la plataforma sempre és al mateix lloc (i els clons hi aterren igual)
    private Vector2 PosicioContinu()
    {
        if (Actiu)
        {
            recorregut += velocitat * Time.fixedDeltaTime;
        }

        float distancia = desplacament.magnitude;
        if (distancia == 0f) return posicioInicial;

        // PingPong puja de 0 a distancia i torna a baixar a 0, una vegada i una altra
        float t = Mathf.PingPong(recorregut, distancia) / distancia;
        return posicioInicial + desplacament * t;
    }

    private bool BotonsActius()
    {
        // Sense botons: una porta es queda tancada, una plataforma no para mai
        if (botons == null || botons.Length == 0) return mode == Mode.Continu;

        foreach (PressureButton boto in botons)
        {
            if (boto == null) continue;

            if (calenTots && !boto.Premut) return false; // en falta un
            if (!calenTots && boto.Premut) return true;  // amb un n'hi ha prou
        }
        return calenTots;
    }

    public void Reiniciar()
    {
        Actiu = false;
        recorregut = 0f;
        rb.position = posicioInicial;
        transform.position = new Vector3(posicioInicial.x, posicioInicial.y, transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 a = Application.isPlaying ? (Vector3)posicioInicial : transform.position;
        Vector3 b = a + (Vector3)desplacament;

        Collider2D c = GetComponent<Collider2D>();
        Vector3 mida = c != null ? c.bounds.size : Vector3.one;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireCube(b, mida);

        if (botons == null) return;

        Gizmos.color = Color.cyan;
        foreach (PressureButton boto in botons)
        {
            if (boto != null)
            {
                Gizmos.DrawLine(transform.position, boto.transform.position);
            }
        }
    }
}
