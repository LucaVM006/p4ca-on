using UnityEngine;
using UnityEngine.EventSystems;

public class BotonDisparo5 : MonoBehaviour,IPointerDownHandler, IPointerUpHandler
{
    public DispararBala5 disparo;

    public void OnPointerDown(PointerEventData eventData)
    {
        disparo.PulsarBoton();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        disparo.SoltarBoton();
    }
}