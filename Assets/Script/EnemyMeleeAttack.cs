using UnityEngine;

public class EnemyMeleeAttack : MonoBehaviour
{
    public int dano = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            float direcao = other.transform.position.x < transform.position.x ? -1f : 1f;
            other.GetComponent<PlayerController>().TomarDano(direcao);
        }
    }


    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            float direcao = other.transform.position.x < transform.position.x ? -1f : 1f;

            other.GetComponent<PlayerController>().TomarDano(direcao);
        }
    }
}