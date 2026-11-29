using UnityEngine;

// Mou un personatge a partir d'InputFrames.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class CharacterMotor : MonoBehaviour
{
    public float forcaMoviment = 10f;
    public float alcadaSalt = 3f; // en cel·les del tilemap (1 cel·la = 1 unitat)
    public float velocitatMaxima = 7f;

    [Header("Detecció de terra")]
    public float distanciaTerra = 0.05f;

    [Header("Aixafament")]
    // Quant ha d'entrar un sòlid dins del personatge per considerar-lo aixafat (unitats)
    public float margeAixafament = 0.1f;
    // Quant de temps seguit ha de durar per morir. En aterrar fort el personatge s'enfonsa
    // un parell de tics abans que la física el tregui; un aixafament de debò no s'acaba
    public float tempsAixafament = 0.15f;

    [Header("Pujar graons")]
    // Alçada màxima d'un graó que es puja caminant, sense saltar (0,5 = 12 px, mitja cel·la)
    public float alcadaPas = 0.5f;
    // Fins on mira endavant per trobar el graó
    public float distanciaPas = 0.05f;
    // Velocitat a la qual s'enfila (unitats/segon). Més baixa = pujada més suau
    public float velocitatPas = 3f;
    // Quant avança un cop és a dalt, perquè acabi amb els peus sobre el graó i no penjant de la cantonada
    public float avancPas = 0.2f;

    public bool EsAlTerra { get; private set; }

    // S'avisa cada tic amb l'InputFrame que s'ha aplicat (el Recorder l'escolta per gravar)
    public event System.Action<InputFrame> FrameAplicat;

    // S'avisa quan un sòlid (porta, plataforma...) ha aixafat el personatge contra una altra cosa
    public event System.Action Aixafat;

    private Rigidbody2D rb;
    private Collider2D col;
    private IInputSource font;
    private ContactFilter2D filtreTerra;
    private readonly Collider2D[] resultatsTerra = new Collider2D[8];
    private readonly RaycastHit2D[] resultatsCast = new RaycastHit2D[8];
    private float tempsAixafat;

    // Pujada d'un graó en curs: on ha d'arribar, cap a quin costat i tics que li queden com a màxim
    private bool pujant;
    private Vector2 objectiuPas;
    private float direccioPas;
    private bool aDaltPas; // fase: false = pujant, true = avançant
    private int ticsPas;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        font = GetComponent<IInputSource>();

        // Tots els colliders menys els triggers (zones, plataformes de clon...)
        filtreTerra = ContactFilter2D.noFilter;
        filtreTerra.useTriggers = false;
    }

    void FixedUpdate()
    {
        if (font == null) return;

        InputFrame input = font.SeguentFrame();
        Aplicar(input);
        FrameAplicat?.Invoke(input);

        tempsAixafat = EstaAixafat() ? tempsAixafat + Time.fixedDeltaTime : 0f;
        if (tempsAixafat >= tempsAixafament)
        {
            tempsAixafat = 0f;
            Aixafat?.Invoke();
        }
    }

    // Col·loca el personatge en un estat concret (per reiniciar o per començar una reproducció)
    public void Teletransportar(Vector2 posicio, Vector2 velocitat)
    {
        rb.position = posicio;
        // També el transform, perquè amb Interpolate no es vegi lliscar des de la posició antiga
        transform.position = new Vector3(posicio.x, posicio.y, transform.position.z);
        rb.linearVelocity = velocitat;
        rb.angularVelocity = 0f;
        tempsAixafat = 0f;
        pujant = false;
    }

    private void Aplicar(InputFrame input)
    {
        EsAlTerra = ComprovarTerra();

        //GRAONS
        if (pujant)
        {
            ContinuarPujada();
        }
        else if (input.moviment != 0 && EsAlTerra)
        {
            PujarGrao(Mathf.Sign(input.moviment));
        }

        //MOVIMENT LATERAL
        if (input.moviment != 0)
        {
            rb.AddForce(new Vector2(input.moviment * forcaMoviment, 0));
        }

        if (Mathf.Abs(rb.linearVelocity.x) > velocitatMaxima)
        {
            rb.linearVelocity = new Vector2(Mathf.Sign(rb.linearVelocity.x) * velocitatMaxima, rb.linearVelocity.y);
        }

        //SALT
        if (input.salt && EsAlTerra)
        {
            // v = √(2·g·h): la velocitat inicial que puja exactament alcadaSalt amb aquesta gravetat.
            float gravetat = Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale;
            float velocitatSalt = Mathf.Sqrt(2f * gravetat * alcadaSalt);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocitatSalt);
        }
    }

    // Si caminant topem amb un obstacle baix, enfila el personatge a sobre (com pujar un esglaó).
    private void PujarGrao(float direccio)
    {
        Bounds b = Limits();
        float peus = b.min.y;
        float davant = direccio > 0 ? b.max.x : b.min.x;

        // 1. Hi ha alguna cosa just davant dels peus, entre el terra i alcadaPas?
        //    Comencem 0,02 per sobre dels peus perquè el terra on som no compti
        const float marge = 0.02f;
        Vector2 centreDavant = new Vector2(davant + direccio * distanciaPas / 2f, peus + marge + (alcadaPas - marge) / 2f);
        Vector2 midaDavant = new Vector2(distanciaPas, alcadaPas - marge);
        if (!HiHaObstacle(centreDavant, midaDavant)) return;

        // 2. Posem una caixa com el personatge just a sobre del graó (alcadaPas més amunt i endavant,
        //    allà on acabarà) i la deixem caure fins que toqui alguna cosa: on s'aturi és on quedarà recolzat.
        //    Una mica més estreta perquè no fregui parets dels costats
        float avanc = distanciaPas + avancPas;
        Vector2 inici = new Vector2(b.center.x + direccio * avanc, b.center.y + alcadaPas);
        Vector2 mida = new Vector2(b.size.x - marge, b.size.y);

        int n = Physics2D.BoxCast(inici, mida, 0f, Vector2.down, filtreTerra, resultatsCast, alcadaPas);
        float caiguda = float.MaxValue;
        for (int i = 0; i < n; i++)
        {
            if (!EsObstacle(resultatsCast[i].collider)) continue;
            caiguda = Mathf.Min(caiguda, resultatsCast[i].distance);
        }

        // Cap contacte: no hauria de passar (hi ha un obstacle), però per si de cas no fem res.
        // Distància 0: la caixa ja comença tocant alguna cosa, és a dir, l'obstacle és més alt
        // que alcadaPas (una paret) o no hi ha lloc per al cap. No es pot pujar
        if (caiguda == float.MaxValue || caiguda <= 0f) return;

        // 3. Comencem a pujar fins a sobre del graó (amb 0,01 de marge perquè no quedi encastat).
        //    La pujada es reparteix en uns quants tics a ContinuarPujada
        //    La destinació és la posició on hem comprovat que hi cap: més amunt i avanc més endavant
        float pujada = alcadaPas - caiguda + 0.01f;
        objectiuPas = new Vector2(rb.position.x + direccio * avanc, rb.position.y + pujada);
        direccioPas = direccio;
        aDaltPas = false;
        // Límit de seguretat: els tics que caldrien més dos. Si alguna cosa l'atura, no s'hi queda enganxat
        ticsPas = Mathf.CeilToInt((pujada + avanc) / (velocitatPas * Time.fixedDeltaTime)) + 2;
        pujant = true;
        ContinuarPujada();
    }

    // Cada tic apropa el personatge a la destinació: primer cap amunt i, quan ja és a dalt, endavant
    // (si avancés alhora, entraria dins del graó). Llegim la posició real cada cop, així el que
    // la gravetat l'hagi fet baixar entre tic i tic es corregeix sol
    private void ContinuarPujada()
    {
        float pas = velocitatPas * Time.fixedDeltaTime;
        Vector2 p = rb.position;

        // Fem servir una fase i no "p.y < objectiu": entre tic i tic la gravetat el fa baixar
        // unes mil·lèsimes, i llavors tornaria a pujar en lloc d'avançar
        if (!aDaltPas)
        {
            p.y = Mathf.MoveTowards(p.y, objectiuPas.y, pas);
            aDaltPas = p.y >= objectiuPas.y;
        }
        else
        {
            p.x = Mathf.MoveTowards(p.x, objectiuPas.x, pas);
        }
        rb.position = p;

        // Sense velocitat vertical: ni cau per la gravetat ni surt disparat cap amunt
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        // Ha arribat quan ja és a dalt i ha passat (o tocat) la x de destinació en la direcció que anava
        bool endavant = direccioPas * (objectiuPas.x - p.x) <= 0f;

        ticsPas--;
        if ((aDaltPas && endavant) || ticsPas <= 0)
        {
            pujant = false;
        }
    }

    private bool HiHaObstacle(Vector2 centre, Vector2 mida)
    {
        int n = Physics2D.OverlapBox(centre, mida, 0f, filtreTerra, resultatsTerra);
        for (int i = 0; i < n; i++)
        {
            if (EsObstacle(resultatsTerra[i])) return true;
        }
        return false;
    }

    // Un sòlid que ens afecta: no som nosaltres ni un personatge fantasma (amb col·lisió ignorada)
    private bool EsObstacle(Collider2D c)
    {
        return c != col && !Physics2D.GetIgnoreCollision(col, c);
    }

    // Els límits reals del personatge. Amb Edge Radius, la vora arrodonida sobresurt de Size;
    // si els bounds de Unity no la inclouen, l'afegim. Sense això, les caixes de terra i de graó
    // quedarien just tocant el terra en lloc de ficar-s'hi, i no detectarien res
    private Bounds Limits()
    {
        Bounds b = col.bounds;
        if (col is BoxCollider2D caixa && caixa.edgeRadius > 0f)
        {
            float ampleReal = (caixa.size.x + 2f * caixa.edgeRadius) * Mathf.Abs(transform.lossyScale.x);
            if (b.size.x < ampleReal - 0.001f)
            {
                b.Expand(2f * caixa.edgeRadius * Mathf.Abs(transform.lossyScale.x)); // Expand suma a la mida total
            }
        }
        return b;
    }

    // Mira si hi ha terra just a sota dels peus amb una caixa prima.
    private bool ComprovarTerra()
    {
        Bounds b = Limits();
        Vector2 centre = new Vector2(b.center.x, b.min.y - distanciaTerra / 2f);
        Vector2 mida = new Vector2(b.size.x * 0.9f, distanciaTerra);

        int n = Physics2D.OverlapBox(centre, mida, 0f, filtreTerra, resultatsTerra);
        for (int i = 0; i < n; i++)
        {
            Collider2D c = resultatsTerra[i];

            // Fantasma
            if (c == col || Physics2D.GetIgnoreCollision(col, c)) continue;

            // Terra o un altre personatge (per enfilar-se a sobre d'un clon)
            if (c.CompareTag("Terra") || c.GetComponent<CharacterMotor>() != null)
            {
                return true;
            }
        }
        return false;
    }

    // Un sòlid normal només toca la vora del personatge. Si un sòlid és dins d'una caixa una mica
    // més petita que el personatge, és que l'ha empès dins d'una altra cosa: aixafat
    private bool EstaAixafat()
    {
        Bounds b = Limits();
        Vector2 mida = new Vector2(b.size.x - 2f * margeAixafament, b.size.y - 2f * margeAixafament);

        int n = Physics2D.OverlapBox(b.center, mida, 0f, filtreTerra, resultatsTerra);
        for (int i = 0; i < n; i++)
        {
            Collider2D c = resultatsTerra[i];

            // Nosaltres mateixos i els altres personatges (els fantasmes es poden encavalcar) no compten
            if (c == col || c.GetComponent<CharacterMotor>() != null) continue;

            return true;
        }
        return false;
    }

    // Dibuixa la caixa de terra a l'escena quan el personatge està seleccionat
    private void OnDrawGizmosSelected()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;

        Bounds b = c.bounds;
        Gizmos.color = EsAlTerra ? Color.green : Color.red;
        Gizmos.DrawWireCube(
            new Vector3(b.center.x, b.min.y - distanciaTerra / 2f, 0),
            new Vector3(b.size.x * 0.9f, distanciaTerra, 0));
    }
}
