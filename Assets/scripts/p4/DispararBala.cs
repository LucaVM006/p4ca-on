using UnityEngine;

public class DispararBala : MonoBehaviour
{
    public GameObject prefabBala;
    GameObject posInicial;
    GameObject cruceta;
    Rigidbody rb;
    public int fuerza = 50;

    void Start()
    {
        posInicial = GameObject.Find("posicionInicial");
        cruceta = GameObject.Find("Cruceta");
    }

    private void OnMouseDown()
    {
        GameObject bala = Instantiate(prefabBala,posInicial.transform.position,Quaternion.identity);
        
        bala.name = "bala";

        rb = bala.GetComponent<Rigidbody>();

        Vector3 direccion = cruceta.transform.position - posInicial.transform.position;

        rb.AddForce(direccion * fuerza);

        GameManager.IncNumBalas();
    }
}
