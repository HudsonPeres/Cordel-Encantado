using UnityEngine;

public class ItemCollectible : MonoBehaviour
{
    public string tipoItem; 

    void Start()
    {
        // Se o jogador já tem o item, destrói ele do mundo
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
            Destroy(gameObject);
        }
    }
}