using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class IntroController : MonoBehaviour
{
    [Header("Configurações")]
    public string nomeProximaFase = "SampleScene"; 
    public GameObject indicadorContinuar; 
    private bool podeContinuar = false;

    void Start()
    {

        if (indicadorContinuar != null) 
        {
            indicadorContinuar.SetActive(false);
        }
        else
        {
            Debug.LogWarning("O Indicador Continuar não foi arrastado no Inspector!");
        }

        StartCoroutine(LiberarContinuar());
    }

    void Update()
    {
        if (podeContinuar)
        {
            bool botaoAcao = Input.GetKeyDown(KeyCode.T) || 
                             Input.GetButtonDown("Fire1") || 
                             Input.GetKeyDown(KeyCode.JoystickButton2) ||
                             Input.GetButtonDown("Submit"); 

            if (botaoAcao)
            {
                SceneManager.LoadScene(nomeProximaFase);
            }
        }
    }

    IEnumerator LiberarContinuar()
    {
        yield return new WaitForSeconds(2f); 
        
        if (indicadorContinuar != null) 
        {
            indicadorContinuar.SetActive(true); 
            indicadorContinuar.transform.SetAsLastSibling(); 
        }
        
        podeContinuar = true;
    }
}