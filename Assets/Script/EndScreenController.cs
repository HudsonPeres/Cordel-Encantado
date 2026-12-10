using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenController : MonoBehaviour
{
    [Header("Configurações")]
    public string nomeCenaMenu = "MainMenu"; 
    private bool jaApertou = false; // evita carregar a cena duas vezes se apertar duas teclas ao mesmo tempo

    void Update()
    {
        if (jaApertou) return;


        bool tecladoOuRato = Input.anyKeyDown;


        bool comando = false;
        for (int i = 0; i < 10; i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.JoystickButton0 + i)))
            {
                comando = true;
                break;
            }
        }


        if (tecladoOuRato || comando)
        {
            jaApertou = true;
            SceneManager.LoadScene(nomeCenaMenu);
        }
    }
}