using UnityEngine;

public class WaterArea : MonoBehaviour
{
    private bool jaColetou = false;

    void Start()
    {
        // Se já tem a água, desativa a área para não tocar o som nem coletar de novo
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
                jaColetou = true; 
            }
        }
    }
}