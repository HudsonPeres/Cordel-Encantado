using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public bool temAgua = false;
    public bool temComida = false;
    public bool temSela = false;

    [Header("UI dos Itens")]
    public Image uiAgua;
    public Image uiComida;
    public Image uiSela;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject); 
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Procura o Painel de Itens (que está ativo na cena)
        GameObject painelItens = GameObject.Find("Painel_Itens");
        
        if (painelItens != null)
        {
            // Procura os filhos dentro do painel (mesmo que estejam inativos)
            Transform agua = painelItens.transform.Find("Item_Agua");
            Transform comida = painelItens.transform.Find("Item_Comida");
            Transform sela = painelItens.transform.Find("Item_Sela");

            if (agua != null) uiAgua = agua.GetComponent<Image>();
            if (comida != null) uiComida = comida.GetComponent<Image>();
            if (sela != null) uiSela = sela.GetComponent<Image>();
        }

        AtualizarUI();
    }

    public void ColetarItem(string tipo)
    {
        if (tipo == "Agua") { temAgua = true; if(uiAgua != null) uiAgua.gameObject.SetActive(true); }
        if (tipo == "Comida") { temComida = true; if(uiComida != null) uiComida.gameObject.SetActive(true); }
        if (tipo == "Sela") { temSela = true; if(uiSela != null) uiSela.gameObject.SetActive(true); }
    }

    public void AtualizarUI()
    {
        if (uiAgua != null) uiAgua.gameObject.SetActive(temAgua);
        if (uiComida != null) uiComida.gameObject.SetActive(temComida);
        if (uiSela != null) uiSela.gameObject.SetActive(temSela);
    }
}