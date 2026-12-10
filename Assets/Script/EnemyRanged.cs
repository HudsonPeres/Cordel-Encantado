using UnityEngine;
using System.Collections;

public class EnemyRanged : MonoBehaviour
{
    [Header("Configurações de Patrulha")]
    public float velocidade = 2f;
    public Transform checkChao;
    public Transform checkParede;
    public float raioCheck = 0.2f;
    public LayerMask camadaChao;

    [Header("Configurações de Combate")]
    public float raioDeteccao = 7f; 
    public Transform player;
    public GameObject prefabProjetil;
    public Transform pontoDeTiro; 

    [Header("Áudio do Inimigo")]
    public AudioClip somTiro;
    
    private Rigidbody2D rb;
    private Animator anim;
    private bool olhandoDireita = true;
    private bool estaAtirando = false;
    private bool podeAtirar = true;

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
        if (player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia <= raioDeteccao)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // Para de andar
            anim.SetFloat("speed", 0);

            // Vira para o jogador
            if ((player.position.x > transform.position.x && !olhandoDireita) ||
                (player.position.x < transform.position.x && olhandoDireita))
            {
                Virar();
            }

            // Se estiver longe o suficiente para atirar e já puder atirar de novo
            if (!estaAtirando && podeAtirar)
            {
                StartCoroutine(Atirar());
            }
        }
        else
        {
            if (!estaAtirando) Patrulhar();
        }
    }

    void Patrulhar()
    {
        anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
        rb.linearVelocity = new Vector2((olhandoDireita ? 1 : -1) * velocidade, rb.linearVelocity.y);

        bool temChao = Physics2D.OverlapCircle(checkChao.position, raioCheck, camadaChao);
        bool temParede = Physics2D.OverlapCircle(checkParede.position, raioCheck, camadaChao);

        if (!temChao || temParede) Virar();
    }

    void Virar()
    {
        olhandoDireita = !olhandoDireita;
        transform.localScale = new Vector3(olhandoDireita ? 1 : -1, 1, 1);
    }

    IEnumerator Atirar()
    {
        estaAtirando = true;
        podeAtirar = false;
        anim.SetTrigger("shootTrigger");
        

        yield return new WaitForSeconds(0.4f); 
        
        // Cria a bala
        GameObject bala = Instantiate(prefabProjetil, pontoDeTiro.position, Quaternion.identity);

        if (AudioManager.instancia != null)
        {
            AudioManager.instancia.TocarSFX(somTiro);
        }
        
        // Diz para a bala qual a direção
        bala.GetComponent<Projectile>().ConfigurarDirecao(olhandoDireita ? 1f : -1f);
        
        // Tempo de recarga entre os tiros
        yield return new WaitForSeconds(1.5f); 
        
        estaAtirando = false;
        podeAtirar = true;
    }

    void OnDrawGizmosSelected()
    {
        if (checkChao != null) Gizmos.DrawWireSphere(checkChao.position, raioCheck);
        if (checkParede != null) Gizmos.DrawWireSphere(checkParede.position, raioCheck);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, raioDeteccao);
    }
}