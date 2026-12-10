using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Configuração de Vida")]
    public int vidaMaxima = 2;
    private int vidaAtual;

    [Header("Invencibilidade (Melee)")]
    public bool temInvencibilidade = true;
    public float tempoInvencivel = 2f;
    private bool estaInvencivel = false;

    [Header("Knockback (Empurrão)")]
    public float forcaKnockbackX = 5f;
    public float forcaKnockbackY = 3f;
    public bool sofreKnockbackNoPrimeiroDano = false; 

    [Header("Respawn (Renascimento)")]
    public float tempoParaRespawn = 60f; 
    private Vector3 posicaoInicial;
    private bool estaMorto = false;

    [Header("Áudio do Inimigo")]
    public AudioClip somDano;
    public float volumeDano = 1.5f; 
    public AudioClip somMorte;
    public float volumeMorte = 1.5f; 

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D[] colisores;
    
    private EnemyPatrol iaMelee;
    private EnemyRanged iaRanged;

    void Start()
    {
        vidaAtual = vidaMaxima;
        posicaoInicial = transform.position; 
        
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        colisores = GetComponents<Collider2D>(); 
        
        iaMelee = GetComponent<EnemyPatrol>();
        iaRanged = GetComponent<EnemyRanged>();
    }

    public void TomarDano(int dano, float direcaoDano)
    {
        if (estaInvencivel || estaMorto) return;

        vidaAtual -= dano;
        if (anim != null) anim.SetTrigger("hurt"); 

        if (somDano != null && AudioManager.instancia != null)
        {
            AudioManager.instancia.TocarSFX(somDano, volumeDano);
        }

        if (vidaAtual <= 0)
        {
            StartCoroutine(MorrerERenascer(direcaoDano));
        }
        else
        {
            if (sofreKnockbackNoPrimeiroDano || vidaAtual == 1) 
            {
                if (rb != null) rb.linearVelocity = new Vector2(direcaoDano * forcaKnockbackX, forcaKnockbackY);
            }

            if (temInvencibilidade)
            {
                StartCoroutine(RotinaInvencibilidade());
            }
        }
    }

    IEnumerator RotinaInvencibilidade()
    {
        estaInvencivel = true;
        for (int i = 0; i < 10; i++)
        {
            if (spriteRenderer != null) spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null) spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        estaInvencivel = false;
    }

    IEnumerator MorrerERenascer(float direcaoDano)
    {
        estaMorto = true;
        
        if (somMorte != null && AudioManager.instancia != null)
        {
            AudioManager.instancia.TocarSFX(somMorte, volumeMorte);
        }

        if (iaMelee != null) iaMelee.enabled = false;
        if (iaRanged != null) iaRanged.enabled = false;
        
        foreach (Collider2D col in colisores) col.enabled = false;

        if (rb != null)
        {
            rb.gravityScale = 3f; 
            rb.linearVelocity = new Vector2(direcaoDano * forcaKnockbackX, forcaKnockbackY);
        }

        yield return new WaitForSeconds(1f);
        
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (rb != null) rb.simulated = false; 

        yield return new WaitForSeconds(tempoParaRespawn);

        while (EstaNaTela(posicaoInicial))
        {
            yield return new WaitForSeconds(0.5f); 
        }

        transform.position = posicaoInicial; 
        vidaAtual = vidaMaxima;              
        estaMorto = false;
        estaInvencivel = false;

        if (spriteRenderer != null) spriteRenderer.enabled = true;
        
        if (rb != null) 
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero; 
        }

        foreach (Collider2D col in colisores) col.enabled = true;
        
        if (iaMelee != null) iaMelee.enabled = true;
        if (iaRanged != null) iaRanged.enabled = true;

        if (anim != null)
        {
            if (iaMelee != null) anim.Play("Idle"); 
            if (iaRanged != null) anim.Play("Ranged_Idle"); 
        }
    }

    bool EstaNaTela(Vector3 posicao)
    {
        if (Camera.main == null) return false;
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(posicao);
        bool visivel = viewportPos.x >= 0 && viewportPos.x <= 1 && viewportPos.y >= 0 && viewportPos.y <= 1 && viewportPos.z > 0;
        return visivel;
    }
}