using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [Header("Interface")]
    public GameObject painelPausa;
    public string nomeCenaMenu = "MainMenu";
    
    [Header("Seleção de Botões")]
    public GameObject primeiroBotao;

    private bool estaPausado = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.JoystickButton7))
        {
            if (estaPausado) ContinuarJogo();
            else PausarJogo();
        }
    }

    public void PausarJogo()
    {
        estaPausado = true;
        painelPausa.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (EventSystem.current != null && primeiroBotao != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primeiroBotao);
        }
    }

    public void ContinuarJogo()
    {
        estaPausado = false;
        painelPausa.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void VoltarAoMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (AudioManager.instancia != null)
        {
            AudioSource[] sources = AudioManager.instancia.GetComponents<AudioSource>();
            if (sources.Length > 0) sources[0].Stop();
        }

        SceneManager.LoadScene(nomeCenaMenu);
    }
}