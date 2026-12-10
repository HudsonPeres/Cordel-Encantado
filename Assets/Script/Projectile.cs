using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float velocidade = 10f;
    public int dano = 1;
    private float direcao = 1f; 

    public void ConfigurarDirecao(float dir)
    {
        direcao = dir;
    }

    void Start()
    {
        // Destroi a bala depois de 3 segundos 
        Destroy(gameObject, 3f); 
    }

    void Update()
    {
        // Move a bala para a direita ou esquerda
        transform.Translate(Vector2.right * direcao * velocidade * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Dstroi se bater no jogador
        if (other.CompareTag("Player"))
        {
            float dirEmpurrao = other.transform.position.x < transform.position.x ? -1f : 1f;
            other.GetComponent<PlayerController>().TomarDano(dirEmpurrao);
            Destroy(gameObject); // A bala desaparece ao acertar
        }
        // destroi se bater no layer Ground
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject); // A bala desaparece ao bater na parede
        }
    }
}