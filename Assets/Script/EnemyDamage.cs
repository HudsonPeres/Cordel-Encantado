using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int dano = 1;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            float direcao = collision.transform.position.x < transform.position.x ? -1f : 1f;
            

            collision.gameObject.GetComponent<PlayerController>().TomarDano(direcao);
        }
    }
}