using UnityEngine;
using UnityEngine.SceneManagement;

public class RunnerManager : MonoBehaviour
{
    [Header("Configurações de Corrida")]
    public float velocidadeInicial = 8f;
    public float velocidadeMaxima = 16f; 
    public float tempoTotalCorrida = 90f; 

    [Header("Referências")]
    public Transform teobaldo; 

    [Header("Áudio")]
    public AudioClip somRelincho; 

    private float tempoDecorrido = 0f;
    private Rigidbody2D rbTeobaldo;
    private bool correndo = true;
    private Animator anim;
    private AudioSource audioSourceTeobaldo; 

    void Start()
    {
        if (teobaldo != null)
        {
            rbTeobaldo = teobaldo.GetComponent<Rigidbody2D>();
            anim = teobaldo.GetComponent<Animator>();
            audioSourceTeobaldo = teobaldo.GetComponent<AudioSource>(); 
        }

        if (audioSourceTeobaldo != null) 
        {
            audioSourceTeobaldo.Play();
        }
    }

    void Update()
    {
        if (!correndo || rbTeobaldo == null) return;

        tempoDecorrido += Time.deltaTime;

        // Velocidade base que vai aumentando com o tempo
        float progresso = tempoDecorrido / tempoTotalCorrida;
        float velocidadeBase = Mathf.Lerp(velocidadeInicial, velocidadeMaxima, progresso);

        float inputVertical = Input.GetAxisRaw("Vertical"); 
        
        float modificadorVelocidade = 0f;
        if (inputVertical > 0.1f) 
            modificadorVelocidade = 3f; // Acelera
        else if (inputVertical < -0.1f) 
            modificadorVelocidade = -3f; // Freia

        // Aplica a velocidade final e nunca deixa ficar negativo para ele não andar para trás)
        float velocidadeAtual = Mathf.Max(1f, velocidadeBase + modificadorVelocidade);

        rbTeobaldo.linearVelocity = new Vector2(velocidadeAtual, rbTeobaldo.linearVelocity.y);

        if (anim != null)
        {
            anim.SetFloat("speed", Mathf.Abs(rbTeobaldo.linearVelocity.x));
            anim.SetFloat("yVelocity", rbTeobaldo.linearVelocity.y);
        }
    }

    public void FinalizarCorrida()
    {
        correndo = false;
        if (rbTeobaldo != null) rbTeobaldo.linearVelocity = Vector2.zero; 
        if (anim != null) anim.SetFloat("speed", 0f); 

        AudioSource[] sources = teobaldo.GetComponents<AudioSource>();
        if (sources.Length >= 2)
        {
            sources[0].Stop(); 
            if (somRelincho != null) sources[1].PlayOneShot(somRelincho);
        }
        
        TeobaldoJump jumpScript = teobaldo.GetComponent<TeobaldoJump>();
        if (jumpScript != null) jumpScript.enabled = false;
    }
}