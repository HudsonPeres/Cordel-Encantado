using UnityEngine;

public class TeobaldoJump : MonoBehaviour
{
    public float forcaPulo = 12f;
    public Transform groundCheck;
    public float raioCheck = 0.2f;
    public LayerMask camadaChao;

    [Header("Pulo Variável")]
    [Range(0f, 1f)]
    public float multiplicadorQueda = 0.5f; 

    [Header("Áudio")]
    public AudioClip somPulo;

    private Rigidbody2D rb;
    private bool estaNoChao;
    private Animator anim;
    private AudioSource audioGalope; 
    private AudioSource audioSFX;    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length >= 2)
        {
            audioGalope = sources[0]; 
            audioSFX = sources[1];    
        }
    }

    void Update()
    {
        if (groundCheck != null)
            estaNoChao = Physics2D.OverlapCircle(groundCheck.position, raioCheck, camadaChao);

        // Controle do som do galope
        if (audioGalope != null && audioGalope.clip != null)
        {
            if (estaNoChao)
            {
                if (!audioGalope.isPlaying) audioGalope.UnPause();
            }
            else
            {
                if (audioGalope.isPlaying) audioGalope.Pause();
            }
        }

        // Apertar para pular (Teclado: Espaço ou W / Controle: Botão A)
        if ((Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.JoystickButton0)) && estaNoChao)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
            
            if (somPulo != null && audioSFX != null)
            {
                audioSFX.PlayOneShot(somPulo);
            }
        }

        // Soltar para cortar o pulo (Teclado ou Controle)
        if ((Input.GetButtonUp("Jump") || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.JoystickButton0)) && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * multiplicadorQueda);
        }
        
        if (anim != null) anim.SetBool("isGrounded", estaNoChao);
    }
}