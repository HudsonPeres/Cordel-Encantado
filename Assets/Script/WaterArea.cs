using UnityEngine;

public class WaterArea : MonoBehaviour
{
    private bool jaColetou = false;
    public AudioClip somColeta; 

    void Start()
    {
        if (GameManager.instancia != null && GameManager.instancia.temAgua)
        {
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !jaColetou)
        {
            if (GameManager.instancia != null)
            {
                GameManager.instancia.ColetarItem("Agua");
                
                // Toca o som de coleta
                if (somColeta != null && AudioManager.instancia != null)
                {
                    AudioManager.instancia.TocarSFX(somColeta);
                }

                jaColetou = true; 
            }
        }
    }
}