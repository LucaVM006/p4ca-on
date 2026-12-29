using UnityEngine;

public class DispararBala6 : MonoBehaviour
{
    public GameObject prefabBala;
    GameObject posInicial;
    GameObject cruceta;
    Rigidbody rb;
    float fuerza = 0;
    float tiempoInicial;

    void Start()
    {
        posInicial = GameObject.Find("posicionInicial");
        cruceta = GameObject.Find("Cruceta");
    }

    private void OnMouseDown()
    {
        if (GameManager6.partidaTerminada)
        {
            return;
        }
        tiempoInicial = Time.time;
    }

    private void OnMouseUp()
    {
        if (GameManager6.partidaTerminada)
        {
            return;
        }
        float pulsado = Time.time - tiempoInicial;

        fuerza = pulsado * 100 / 2;

        if (fuerza > 100)
        {
            fuerza = 100;
        }
        if (fuerza < 20)
        {
            fuerza = 20;
        }

        GameManager6.CalculoPotencia(fuerza);

        GameObject bala = Instantiate(prefabBala, posInicial.transform.position, Quaternion.identity);

        bala.name = "bala";

        rb = bala.GetComponent<Rigidbody>();

        Vector3 direccion = cruceta.transform.position - posInicial.transform.position;

        rb.AddForce(direccion * fuerza);

        GameManager6.IncNumBalas();
    }
    public void PulsarBoton()
    {
        if (GameManager6.partidaTerminada)
        {
            return;
        }
        OnMouseDown();
    }

    public void SoltarBoton()
    {
        if (GameManager6.partidaTerminada)
        {
            return;
        }
        OnMouseUp();
    }
}