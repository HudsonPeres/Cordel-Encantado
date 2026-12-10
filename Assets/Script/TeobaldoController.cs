using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;
using System.Collections;

public class TeobaldoController : MonoBehaviour
{
    [Header("UI - Textos")]
    public GameObject painelCordel;
    public TextMeshProUGUI textoCordel; 
    
    [Header("UI - Indicador de Continuar")]
    public GameObject indicadorContinuar; 

    [Header("Configurações")]
    public string nomeProximaFase = "Fase_1_2"; 

    private bool jogadorPerto = false;
    private bool estaConversando = false;
    private bool temItensParaAvancar = false;
    private Coroutine piscarCoroutine;

    void Start()
    {
        painelCordel.SetActive(false);
        if (indicadorContinuar != null) indicadorContinuar.SetActive(false);
    }

    void Update()
    {
        
        bool botaoAcao = Input.GetKeyDown(KeyCode.T) || 
                         Input.GetButtonDown("Fire1") || 
                         Input.GetKeyDown(KeyCode.JoystickButton2);

        // Se o jogador estiver perto e apertar o botão
        if (jogadorPerto && botaoAcao)
        {
            if (!estaConversando)
            {
                AbrirDialogo();
            }
            else
            {
                FecharDialogo();
            }
        }
    }

    void AbrirDialogo()
    {
        estaConversando = true;
        painelCordel.SetActive(true);

        // Verifica se tem os itens
        temItensParaAvancar = GameManager.instancia.temAgua && GameManager.instancia.temComida && GameManager.instancia.temSela;

        if (temItensParaAvancar)
        {
            textoCordel.text = "Com a sela, a água e o pão, \nO Teobaldo vai marchar, \nJoão Barros monta ligeiro, \nPra Salete resgatar!";}

        else
        {
            textoCordel.text = "Pra o Teobaldo avançar, \nTem que os três itens achar: \nÁgua, sela e a comida,\nVolte atrás pra buscar.";

        }


        if (indicadorContinuar != null)
        {
            indicadorContinuar.SetActive(true);
            if (piscarCoroutine != null) StopCoroutine(piscarCoroutine);
            piscarCoroutine = StartCoroutine(PiscarIndicador());
        }
    }

    void FecharDialogo()
    {
        estaConversando = false;
        painelCordel.SetActive(false);
        
        if (indicadorContinuar != null)
        {
            indicadorContinuar.SetActive(false);
            if (piscarCoroutine != null) StopCoroutine(piscarCoroutine);
        }


        if (temItensParaAvancar)
        {
            StartCoroutine(CarregarProximaFase());
        }
    }

    IEnumerator PiscarIndicador()
    {
        while (estaConversando)
        {
            indicadorContinuar.SetActive(!indicadorContinuar.activeSelf);
            yield return new WaitForSeconds(0.8f);
        }
    }

    IEnumerator CarregarProximaFase()
    {

        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(nomeProximaFase);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = false;

            if (estaConversando)
            {
                FecharDialogo();
            }
        }
    }
}