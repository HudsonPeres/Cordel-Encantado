using UnityEngine;

public class HitboxController : MonoBehaviour
{
    public int dano = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Inimigo") || other.gameObject.layer == LayerMask.NameToLayer("Inimigo"))
        {
            // Tenta achar o script de inimigo normal
            EnemyHealth inimigo = other.GetComponent<EnemyHealth>();
            if (inimigo != null)
            {
                float direcao = other.transform.position.x > transform.root.position.x ? 1f : -1f;
                inimigo.TomarDano(dano, direcao);
            }
            
            // Tenta achar o script de Tonho
            BossController chefe = other.GetComponent<BossController>();
            if (chefe != null)
            {
                float direcao = other.transform.position.x > transform.root.position.x ? 1f : -1f;
                chefe.TomarDano(dano, direcao);
            }
        }
    }
}