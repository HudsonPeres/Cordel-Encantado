using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Status e Vida")]
    public int vidaFase1 = 3;
    public int vidaFase2 = 3;
    private int vidaAtual;
    private bool faseLobisomem = false;
    private bool invulneravel = false;
    private bool emDialogo = false;
    private bool estaMorto = false;

    [Header("Movimento e Distâncias")]
    public float velocidadeHumano = 3f;
    public float velocidadeLobisomem = 6f;
    public float distanciaMelee = 4f; 
    public float distanciaRanged = 7f; 
    public Transform player;

    [Header("Ataques e Dano")]
    public GameObject hitboxMelee;
    public GameObject prefabProjetil;
    public Transform pontoDeTiro;
    public float cooldownAtaque = 2.5f;
    public float forcaKnockbackX = 5f;
    public float forcaKnockbackY = 3f;
    private float tempoUltimoAtaque;
    private bool estaEmKnockback = false;

    [Header("Áudio")]
    public AudioClip somDano;
    public AudioClip somMelee;
    public AudioClip somTiro;
    private AudioSource audioSource;

    [Header("Drop de Vida")]
    public GameObject prefabCoracao;
    [Range(0f, 1f)] public float chanceDrop = 0.5f;

    [Header("Interface e Diálogos")]
    public GameObject painelCordel;
    public TextMeshProUGUI textoCordel;
    public GameObject indicadorContinuar;
    public string nomeProximaFaseFinal = "EndScreen";

    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>(); 
        
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        
        vidaAtual = vidaFase1;
        if (painelCordel != null) painelCordel.SetActive(false);
    }

    void Update()
    {
        // 1. VERIFICA O DIÁLOGO PRIMEIRO (Mesmo se estiver morto, precisamos de fechar a caixa)
        if (emDialogo)
        {
            bool botaoAcao = Input.GetKeyDown(KeyCode.T) || 
                             Input.GetButtonDown("Fire1") || 
                             Input.GetKeyDown(KeyCode.JoystickButton2);
            if (botaoAcao) FecharDialogo();
            return; 
        }

        // 2. Agora sim, se estiver morto, ignora o resto da IA
        if (estaMorto) return; 

        // 3. Se estiver invencível ou a levar knockback, ignora o resto
        if (invulneravel || estaEmKnockback || player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        if (player.position.x > transform.position.x && transform.localScale.x < 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (player.position.x < transform.position.x && transform.localScale.x > 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        if (distancia <= distanciaMelee)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            anim.SetFloat("speed", 0);

            if (Time.time > tempoUltimoAtaque + cooldownAtaque)
            {
                StartCoroutine(AtacarMelee());
            }
        }
        else if (!faseLobisomem && distancia <= distanciaRanged)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            anim.SetFloat("speed", 0);

            if (Time.time > tempoUltimoAtaque + cooldownAtaque)
            {
                StartCoroutine(AtacarRanged());
            }
        }
        else
        {
            float velAtual = faseLobisomem ? velocidadeLobisomem : velocidadeHumano;
            rb.linearVelocity = new Vector2(Mathf.Sign(player.position.x - transform.position.x) * velAtual, rb.linearVelocity.y);
            anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
        }
    }

    public void TomarDano(int dano, float direcaoDano)
    {
        if (invulneravel || emDialogo || estaMorto) return;

        vidaAtual--;
        
        anim.ResetTrigger("melee");
        anim.ResetTrigger("ranged");
        anim.SetTrigger("hurt");
        
        if (somDano != null && audioSource != null)
        {
            audioSource.PlayOneShot(somDano);
        }
        
        estaEmKnockback = true;
        rb.linearVelocity = new Vector2(direcaoDano * forcaKnockbackX, forcaKnockbackY);

        StartCoroutine(RotinaDano());

        if (vidaAtual <= 0)
        {
            if (!faseLobisomem)
            {
                vidaAtual = 0;
                IniciarTransformacao();
            }
            else
            {
                vidaAtual = 0;
                IniciarMorte();
            }
        }
    }

    IEnumerator RotinaDano()
    {
        invulneravel = true;
        
        for (int i = 0; i < 10; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

        invulneravel = false;
        estaEmKnockback = false;
    }

    void IniciarTransformacao()
    {
        invulneravel = true; 
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic; 
        
        AbrirDialogo("A máscara do cangaceiro cai...\nTonho Tinhoso é um LOBISOMEM! \n'Prepare-se, João Barros!'");
        StartCoroutine(RotinaTransformacao());
    }

    IEnumerator RotinaTransformacao()
    {
        while (emDialogo) yield return null;

        anim.SetTrigger("transform");
        yield return new WaitForSeconds(2.5f); 

        faseLobisomem = true;
        vidaAtual = vidaFase2;
        anim.SetBool("isPhase2", true);
        
        if (prefabCoracao != null && Random.value <= chanceDrop)
            Instantiate(prefabCoracao, transform.position, Quaternion.identity);

        rb.bodyType = RigidbodyType2D.Dynamic;
        invulneravel = false; 
        tempoUltimoAtaque = Time.time;
    }

    void IniciarMorte()
    {
        estaMorto = true; 
        invulneravel = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        hitboxMelee.SetActive(false); 
        
        AbrirDialogo("Com um golpe certeiro, o mal é derrotado!\nJoão Barros resgata Maria Salete das garras do Lobisomem.\nO sertão volta a ter paz!");
        StartCoroutine(RotinaMorte());
    }

    IEnumerator RotinaMorte()
    {
        while (emDialogo) yield return null;

        // Garante que o tempo do jogo volta ao normal
        Time.timeScale = 1f; 

        anim.SetTrigger("death");
        
        // Usa Realtime para garantir que espera 2 segundos reais, mesmo se o jogo pausar
        yield return new WaitForSecondsRealtime(2f); 

        Debug.Log("Carregando cena: " + nomeProximaFaseFinal);
        SceneManager.LoadScene(nomeProximaFaseFinal);
    }

    void AbrirDialogo(string mensagem)
    {
        emDialogo = true;
        Time.timeScale = 0f; 
        painelCordel.SetActive(true);
        textoCordel.text = mensagem;
        if (indicadorContinuar != null) indicadorContinuar.SetActive(true);
    }

    void FecharDialogo()
    {
        emDialogo = false;
        Time.timeScale = 1f; 
        painelCordel.SetActive(false);
        if (indicadorContinuar != null) indicadorContinuar.SetActive(false);
    }

    IEnumerator AtacarMelee()
    {
        tempoUltimoAtaque = Time.time;
        anim.SetTrigger("melee");
        
        if (somMelee != null && audioSource != null)
            audioSource.PlayOneShot(somMelee);

        yield return new WaitForSeconds(0.4f); 
        hitboxMelee.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        hitboxMelee.SetActive(false);
    }

    IEnumerator AtacarRanged()
    {
        tempoUltimoAtaque = Time.time;
        anim.SetTrigger("ranged");
        
        if (somTiro != null && audioSource != null)
            audioSource.PlayOneShot(somTiro);

        yield return new WaitForSeconds(0.6f); 
        
        float distanciaAtual = Vector2.Distance(transform.position, player.position);
        if (distanciaAtual <= distanciaMelee) yield break; 

        if (prefabProjetil != null && pontoDeTiro != null)
        {
            GameObject bala = Instantiate(prefabProjetil, pontoDeTiro.position, Quaternion.identity);
            bala.GetComponent<Projectile>().ConfigurarDirecao(transform.localScale.x > 0 ? 1f : -1f);
        }
    }
}