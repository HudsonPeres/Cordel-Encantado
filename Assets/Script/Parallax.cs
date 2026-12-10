using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Header("Configuração do Parallax")]
    [Tooltip("0 = Não se move (fundo infinito). 1 = Move igual ao jogador. Use valores entre 0.1 e 0.8 para dar profundidade.")]
    public float efeitoParallax = 0.5f;

    private float posicaoInicialX;
    private Transform cameraTransform;
    private float cameraInicialX;

    void Start()
    {
        // Guarda a posição inicial do objeto e da câmara
        posicaoInicialX = transform.position.x;
        cameraTransform = Camera.main.transform;
        cameraInicialX = cameraTransform.position.x;
    }

    void LateUpdate() // LateUpdate  para evitar que o fundo fique a "tremer"
    {

        float distanciaCamera = cameraTransform.position.x - cameraInicialX;
        
        // Move o fundo com base nessa distância e na força do efeito
        transform.position = new Vector3(posicaoInicialX + (distanciaCamera * efeitoParallax), transform.position.y, transform.position.z);
    }
}