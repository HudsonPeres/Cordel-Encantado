using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    private Vector3 escalaNormal;
    public float multiplicadorSelecao = 1.2f;

    void Awake()
    {
        // Tenta guardar o tamanho no Awake
        AtualizarEscalaNormal();
    }

    void OnEnable()
    {
        // Quando o Painel_Pausa for ativado, ele guarda o tamanho real novamente
        AtualizarEscalaNormal();
    }

    void AtualizarEscalaNormal()
    {
        // Se o tamanho atual não for zero, guarda-o. Se for zero, usa 1 como segurança.
        if (transform.localScale != Vector3.zero)
            escalaNormal = transform.localScale;
        else
            escalaNormal = Vector3.one;
    }

    public void OnSelect(BaseEventData eventData)
    {
        transform.localScale = escalaNormal * multiplicadorSelecao; 
    }

    public void OnDeselect(BaseEventData eventData)
    {
        transform.localScale = escalaNormal; 
    }
}