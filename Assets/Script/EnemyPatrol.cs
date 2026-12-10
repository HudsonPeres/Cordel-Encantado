using UnityEngine;
using System.Collections;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Configurações de Patrulha")]
    public float velocidade = 2f;
    public Transform checkChao;
    public Transform checkParede;
    public float raioCheck = 0.2f;
    public LayerMask camadaChao;

    [Header("Configurações de Combate")]
    public float raioDeteccao = 4f; 
    public Transform player;
    public GameObject sensorAtaque;

    [Header("Áudio do Inimigo")]
    public AudioClip somEspadadaInimigo;
    
    private Rigidbody2D rb;
    private Animator anim;
    private bool olhandoDireita = true;
    private bool estaAtacando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (estaAtacando || player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia <= raioDeteccao)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetFloat("speed", 0);
            
            if ((player.position.x > transform.position.x && !olhandoDireita) ||
                (player.position.x < transform.position.x && olhandoDireita))
            {
                Virar();
            }

            StartCoroutine(Atacar());
        }
        else
        {
            Patrulhar();
        }
    }

    void Patrulhar()
    {
        anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
        rb.linearVelocity = new Vector2((olhandoDireita ? 1 : -1) * velocidade, rb.linearVelocity.y);

        bool temChao = Physics2D.OverlapCircle(checkChao.position, raioCheck, camadaChao);
        bool temParede = Physics2D.OverlapCircle(checkParede.position, raioCheck, camadaChao);

        if (!temChao || temParede)
        {
            Virar();
        }
    }

    void Virar()
    {
        olhandoDireita = !olhandoDireita;
        transform.localScale = new Vector3(olhandoDireita ? 1 : -1, 1, 1);
    }

    IEnumerator Atacar()
    {
        estaAtacando = true;
        anim.SetTrigger("attackTrigger");

        if (AudioManager.instancia != null)
        {
            AudioManager.instancia.TocarSFX(somEspadadaInimigo);
        }
        
        yield return new WaitForSeconds(0.3f); 
        sensorAtaque.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        sensorAtaque.SetActive(false);
        yield return new WaitForSeconds(1f); 

        estaAtacando = false;
    }

    void OnDrawGizmosSelected()
    {
        if (checkChao != null) Gizmos.DrawWireSphere(checkChao.position, raioCheck);
        if (checkParede != null) Gizmos.DrawWireSphere(checkParede.position, raioCheck);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, raioDeteccao);
    }
}