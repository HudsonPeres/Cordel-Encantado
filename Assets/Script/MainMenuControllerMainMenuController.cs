using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void IniciarJogo()
    {

        SceneManager.LoadScene("Intro"); 
    }

    public void SairJogo()
    {
        Debug.Log("O jogo fechou!");
        Application.Quit(); // Fecha o jogo compilado
        

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}