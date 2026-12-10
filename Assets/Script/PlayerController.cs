using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeAndar = 6f;
    public float velocidadeCorrer = 10f;
    public float forcaPulo = 12f;

    [Header("Verificações")]
    public Transform groundCheck;
    public float raioCheck = 0.2f;
    public LayerMask camadaChao;

    [Header("Combate")]
    public GameObject attackHitbox;
    private float tempoAtaque = 0f;
    private bool estaAtacando = false;

    [Header("Dano e Invencibilidade")]
    public float forcaKnockbackX = 8f;
    public float forcaKnockbackY = 5f;

    private bool estaEmKnockback = false;
    private bool estaInvencivel = false;
    private SpriteRenderer spriteRenderer;

    [Header("Sistema de Vida")]
    public bool modoImortal = true; 
    public int vidaMaxima = 5;
    private int vidaAtual;
    public Image[] coracoesUI; 

    [Header("Áudios do Herói")]
    public AudioClip somEspadada;
    public AudioClip somDano;
    public AudioClip somMorte;

    public Image telaPreta;
    private bool estaMorto = false; 
    private bool podeMover = true;

    private Rigidbody2D rb;
    private Animator anim;
    private bool estaNoChao;
    private float movimentoHorizontal;
    private bool estaCorrendo = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        vidaAtual = vidaMaxima;
        podeMover = true;
        estaMorto = false;
        AtualizarHUD();
    }

    void Update()
    {
        
        if (groundCheck != null)
        {
            estaNoChao = Physics2D.OverlapCircle(groundCheck.position, raioCheck, camadaChao);
        }

        if (estaMorto || !podeMover) return;

        if (estaEmKnockback)
        {
            if (estaNoChao && rb.linearVelocity.y <= 0)
            {
                estaEmKnockback = false;
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y); 
            }
            else
            {
                return; 
            }
        }

        movimentoHorizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && estaNoChao && !estaAtacando)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            estaCorrendo = !estaCorrendo;
        }

        if (movimentoHorizontal > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (movimentoHorizontal < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        if (Input.GetKeyDown(KeyCode.T) && !estaAtacando)
        {
            Atacar();
        }

        if (estaAtacando)
        {
            tempoAtaque -= Time.deltaTime;
            if (tempoAtaque <= 0)
            {
                estaAtacando = false;
                if (attackHitbox != null)
                    attackHitbox.SetActive(false);
            }
        }

        if (anim != null)
        {
            anim.SetFloat("speed", Mathf.Abs(movimentoHorizontal));
            anim.SetBool("isGrounded", estaNoChao);
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
            anim.SetBool("isRunning", estaCorrendo);
        }
    }

    void Atacar()
    {
        if (AudioManager.instancia != null)
            AudioManager.instancia.TocarSFX(somEspadada);

        if (anim != null)
        {
            anim.ResetTrigger("attack");
            anim.ResetTrigger("attackWalk");
            anim.ResetTrigger("attackRun");
            anim.ResetTrigger("attackJump");

            if (!estaNoChao)
                anim.SetTrigger("attackJump");
            else if (movimentoHorizontal != 0 && estaCorrendo)
                anim.SetTrigger("attackRun");
            else if (movimentoHorizontal != 0)
                anim.SetTrigger("attackWalk");
            else
                anim.SetTrigger("attack");
        }

        estaAtacando = true;
        if (attackHitbox != null) attackHitbox.SetActive(true);
        tempoAtaque = 0.4f;
    }

    void AtualizarHUD()
    {
        if (coracoesUI == null) return;
        for (int i = 0; i < coracoesUI.Length; i++)
        {
            if (coracoesUI[i] == null) continue;
            coracoesUI[i].enabled = (i < vidaAtual);
        }
    }

    public void Curar(int quantidade)
    {
        vidaAtual += quantidade;
        if (vidaAtual > vidaMaxima) vidaAtual = vidaMaxima;
        AtualizarHUD();
    }

    public void TomarDano(float direcaoDano)
    {
        if (estaInvencivel || estaMorto) return;

        if (AudioManager.instancia != null)
            AudioManager.instancia.TocarSFX(somDano);

        if (!modoImortal)
        {
            vidaAtual--;
            AtualizarHUD();
            
            if (vidaAtual <= 0)
            {
                estaInvencivel = true; 
                estaEmKnockback = true;
                rb.linearVelocity = new Vector2(direcaoDano * forcaKnockbackX, forcaKnockbackY);
                Morrer(); 
                return;
            }
        }

        estaInvencivel = true;
        estaEmKnockback = true;

        if (anim != null) anim.SetTrigger("hurt");

        rb.linearVelocity = new Vector2(direcaoDano * forcaKnockbackX, forcaKnockbackY);
        StartCoroutine(RotinaInvencibilidade());
    }

    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Hazard"))
        {
            MorrerInstantaneamente();
        }
    }

    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Hazard"))
        {
            MorrerInstantaneamente();
        }
    }

    // --- Função de Morte Instantânea ---
    void MorrerInstantaneamente()
    {
        if (estaMorto) return; 

        Debug.Log("O João caiu nos espinhos!");
        

        vidaAtual = 0;
        AtualizarHUD();


        Morrer(); 
    }

    void Morrer()
    {
        if (estaMorto) return;
        estaMorto = true;

        Debug.Log("O João morreu! Iniciando sequência de morte...");
        podeMover = false;

        if (AudioManager.instancia != null)
            AudioManager.instancia.TocarSFX(somMorte);

        if (anim != null) anim.SetTrigger("death");

        StartCoroutine(RotinaMorte());
    }

    IEnumerator RotinaMorte()
    {
        // Espera o knockback e a animação de morte
        yield return new WaitForSeconds(2f);

        // Ativa a tela preta e escurece
        if (telaPreta != null)
        {
            telaPreta.gameObject.SetActive(true);
            Color cor = telaPreta.color;
            float tempoTransicao = 1.5f; 
            float tempoDecorrido = 0f;

            while (tempoDecorrido < tempoTransicao)
            {
                tempoDecorrido += Time.deltaTime;
                cor.a = Mathf.Lerp(0f, 1f, tempoDecorrido / tempoTransicao);
                telaPreta.color = cor;
                yield return null;
            }
            cor.a = 1f; 
            telaPreta.color = cor;
        }

        // Espera meio segundo e recarrega
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator RotinaInvencibilidade()
    {
        for (int i = 0; i < 10; i++)
        {
            if (spriteRenderer != null) spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null) spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        estaInvencivel = false;
    }

    void FixedUpdate()
    {
        // Se estiver morto, verifica se está no chão e para o escorregamento
        if (estaMorto)
        {
            if (estaNoChao)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y); 
            }
            return;
        }

        if (!podeMover) return;
        if (estaEmKnockback) return;

        if (estaNoChao && Mathf.Abs(movimentoHorizontal) < 0.1f)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float velocidadeAtual = estaCorrendo ? velocidadeCorrer : velocidadeAndar;
        rb.linearVelocity = new Vector2(movimentoHorizontal * velocidadeAtual, rb.linearVelocity.y);
    }
}