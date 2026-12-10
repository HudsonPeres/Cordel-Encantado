using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instancia;

    [Header("Músicas")]
    public AudioClip musicaMenuIntro; 
    public AudioClip musicaJogo;      

    [Header("Efeitos Sonoros (SFX)")]
    public AudioSource sfxSource; 

    private AudioSource audioSourceMusica;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            
            audioSourceMusica = GetComponent<AudioSource>(); 
            
            if (sfxSource == null) 
            {
                AudioSource[] sources = GetComponents<AudioSource>();
                if (sources.Length > 1) sfxSource = sources[1];
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Garante que a música toca logo na primeira cena
        if (SceneManager.GetActiveScene().name == "MainMenu" || SceneManager.GetActiveScene().name == "Intro")
            TrocarMusica(musicaMenuIntro);
        else
            TrocarMusica(musicaJogo);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu" || scene.name == "Intro")
            TrocarMusica(musicaMenuIntro);
        else
            TrocarMusica(musicaJogo);
    }

    void TrocarMusica(AudioClip novaMusica)
    {
        if (novaMusica == null || audioSourceMusica == null) return;
        
        // CORREÇÃO: Verifica se a música é a mesma E se já está a tocar
        if (audioSourceMusica.clip == novaMusica && audioSourceMusica.isPlaying) return;
        
        audioSourceMusica.clip = novaMusica;
        audioSourceMusica.Play();
    }

    public void TocarSFX(AudioClip clip, float volumeMultiplicador = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volumeMultiplicador); 
        }
    }
}