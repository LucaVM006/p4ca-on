using UnityEngine;
using UnityEngine.EventSystems;

public class BotonDisparo6 : MonoBehaviour,IPointerDownHandler, IPointerUpHandler
{
    public DispararBala6 disparo;

    public void OnPointerDown(PointerEventData eventData)
    {
        disparo.PulsarBoton();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        disparo.SoltarBoton();
    }
}