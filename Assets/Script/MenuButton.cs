using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    private Vector3 escalaNormal;
    [Tooltip("Multiplicador de tamanho ao selecionar. 1.1 = 10% maior.")]
    public float multiplicadorSelecao = 1.2f; // Aumenta 20%

    void Start()
    {

        escalaNormal = transform.localScale;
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