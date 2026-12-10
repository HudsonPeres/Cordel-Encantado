using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int cura = 1;
    public AudioClip somColeta;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (AudioManager.instancia != null)
            {
                AudioManager.instancia.TocarSFX(somColeta);
            }

            // Cura o jogador
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.Curar(cura);
            }
            
            // Destroi o coração do chão
            Destroy(gameObject);
        }
    }
}