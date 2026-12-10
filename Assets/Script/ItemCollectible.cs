using UnityEngine;

public class ItemCollectible : MonoBehaviour
{
    public string tipoItem; 
    public AudioClip somColeta; 

    void Start()
    {
        if (GameManager.instancia != null)
        {
            if (tipoItem == "Agua" && GameManager.instancia.temAgua) Destroy(gameObject);
            if (tipoItem == "Comida" && GameManager.instancia.temComida) Destroy(gameObject);
            if (tipoItem == "Sela" && GameManager.instancia.temSela) Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instancia.ColetarItem(tipoItem);
            
            // Toca o som de coleta
            if (somColeta != null && AudioManager.instancia != null)
            {
                AudioManager.instancia.TocarSFX(somColeta);
            }

            Destroy(gameObject);
        }
    }
}