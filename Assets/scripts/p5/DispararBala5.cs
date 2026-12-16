using UnityEngine;

public class DispararBala5 : MonoBehaviour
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
        tiempoInicial = Time.time;
    }

    private void OnMouseUp()
    {
        float pulsado = Time.time - tiempoInicial;

        fuerza = pulsado * 100 / 5;

        if (fuerza > 100)
        {
            fuerza = 100;
        }
        if (fuerza < 20)
        {
            fuerza = 20;
        }

        GameManager5.CalculoPotencia(fuerza);

        GameObject bala = Instantiate(prefabBala, posInicial.transform.position, Quaternion.identity);

        bala.name = "bala";

        rb = bala.GetComponent<Rigidbody>();

        Vector3 direccion = cruceta.transform.position - posInicial.transform.position;

        rb.AddForce(direccion * fuerza);

        GameManager5.IncNumBalas();
    }
    public void PulsarBoton()
    {
        OnMouseDown();
    }

    public void SoltarBoton()
    {
        OnMouseUp();
    }
}
