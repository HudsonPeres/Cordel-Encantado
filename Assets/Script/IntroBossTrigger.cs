using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IntroBossTrigger : MonoBehaviour
{
    [Header("Referências da Interface")]
    public GameObject painelCordel;
    public TextMeshProUGUI textoCordel;
    public GameObject indicadorContinuar;

    [Header("Referências do Chefe")]
    public BossController tonhoTinhoso; 
    public GameObject paredeInvisivelEsquerda; 
    public GameObject paredeInvisivelDireita;  

    private bool dialogoAberto = false;
    private bool jaAtivou = false;

    void Start()
    {
        if (painelCordel != null) painelCordel.SetActive(false);
        if (indicadorContinuar != null) indicadorContinuar.SetActive(false);
        
        // O chefe começa desligado, só acorda depois do texto
        if (tonhoTinhoso != null) tonhoTinhoso.enabled = false;
    }

    void Update()
    {
        // Só permite fechar o diálogo se ele estiver aberto
        if (dialogoAberto)
        {
            bool botaoAcao = Input.GetKeyDown(KeyCode.T) || 
                             Input.GetButtonDown("Fire1") || 
                             Input.GetKeyDown(KeyCode.JoystickButton2);

            if (botaoAcao)
            {
                FecharDialogo();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Se o jogador pisar no gatilho e ainda não tiver ativado
        if (collision.CompareTag("Player") && !jaAtivou)
        {
            jaAtivou = true;
            AbrirDialogo();
        }
    }

    void AbrirDialogo()
    {
        dialogoAberto = true;
        Time.timeScale = 0f; // Pausa o jogo para o texto
        
        painelCordel.SetActive(true);
        if (indicadorContinuar != null) indicadorContinuar.SetActive(true);

        
        textoCordel.text = "No silêncio da noite, o trovão ecoou,\nJoão Barros avista o temido vilão.\nTonho Tinhoso, com seu facão a brilhar,\nPrepara-se para a luta, a Salete vai resgatar!";
    }

    void FecharDialogo()
    {
        dialogoAberto = false;
        Time.timeScale = 1f; // Despausa o jogo
        
        painelCordel.SetActive(false);
        if (indicadorContinuar != null) indicadorContinuar.SetActive(false);

        // Acorda o chefe para a luta começar
        if (tonhoTinhoso != null) tonhoTinhoso.enabled = true;
        

        if (paredeInvisivelEsquerda != null) paredeInvisivelEsquerda.SetActive(true);
        if (paredeInvisivelDireita != null) paredeInvisivelDireita.SetActive(true);
        

        Destroy(gameObject); 
    }
}