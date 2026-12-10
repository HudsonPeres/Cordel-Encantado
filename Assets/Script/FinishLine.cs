using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinishLine : MonoBehaviour
{
    [Header("Configurações")]
    public string nomeProximaFase = "Fase_1_3"; // Coloque o nome exato da próxima cena
    public RunnerManager runnerManager;
    private bool finalizado = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se foi o Teobaldo que bateu na linha 
        if (collision.CompareTag("Player") && !finalizado)
        {
            finalizado = true;
            Debug.Log("fim da corrida!");

            // Para o Teobaldo e a corrida
            if (runnerManager != null) 
                runnerManager.FinalizarCorrida(); 

            // Inicia a transição para a próxima fase
            StartCoroutine(TransicaoProximaFase());
        }
    }

    IEnumerator TransicaoProximaFase()
    {
        // Espera 2 segundos para o jogador ver que parou
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(nomeProximaFase);
    }
}