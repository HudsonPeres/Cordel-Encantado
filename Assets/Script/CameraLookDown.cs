using UnityEngine;
using Unity.Cinemachine; 

public class CameraLookDown : MonoBehaviour
{
    [Header("Referências")]
    public CinemachineCamera vcam; 

    [Header("Configurações")]
    public float tempoParaBaixar = 2.5f; 
    public float deslocamentoY = -3f;    
    public float velocidadeTransicao = 5f; 

    private CinemachinePositionComposer posComposer;
    private Vector3 offsetOriginal;
    private Vector3 offsetAlvo;
    private float tempoSegurando = 0f;

    void Start()
    {
        if (vcam != null)
        {

            posComposer = vcam.GetComponent<CinemachinePositionComposer>();
            
            if (posComposer != null)
            {
                offsetOriginal = posComposer.TargetOffset;
                offsetAlvo = offsetOriginal;
            }
        }
    }

    void Update()
    {
        if (posComposer == null) return;

        float inputVertical = Input.GetAxisRaw("Vertical");

        if (inputVertical < -0.1f)
        {
            tempoSegurando += Time.deltaTime;

            if (tempoSegurando >= tempoParaBaixar)
            {
                offsetAlvo = offsetOriginal + new Vector3(0, deslocamentoY, 0);
            }
        }
        else
        {
            tempoSegurando = 0f;
            offsetAlvo = offsetOriginal;
        }


        posComposer.TargetOffset = Vector3.Lerp(posComposer.TargetOffset, offsetAlvo, Time.deltaTime * velocidadeTransicao);
    }
}