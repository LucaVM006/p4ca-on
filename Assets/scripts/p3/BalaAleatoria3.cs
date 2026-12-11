using UnityEngine;

public class BalaAleatoria : MonoBehaviour
{
    public GameObject prefabBala;
    public GameObject posInicial;
    public GameObject diana;

    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posInicial = GameObject.Find("posicionInicial");
        diana = GameObject.Find("Diana");
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnMouseDown()
    {
        GameObject bala = Instantiate(prefabBala, posInicial.transform.position, Quaternion.identity);

        rb = bala.GetComponent<Rigidbody>();

        bala.name = "bala";

        float tamaño = Random.Range(0.2f, 2f);
        bala.transform.localScale = Vector3.one * tamaño;

        int fuerza = Random.Range(200, 800);
        Vector3 direccion = diana.transform.position - posInicial.transform.position;
        rb.AddForce(direccion* fuerza);

        int color = Random.Range(0, 5);

        if (color == 0)
            bala.GetComponent<Renderer>().material.color = Color.red;
        else if (color == 1)
            bala.GetComponent<Renderer>().material.color = Color.blue;
        else if (color == 2)
            bala.GetComponent<Renderer>().material.color = Color.green;
        else if (color == 3)
            bala.GetComponent<Renderer>().material.color = Color.yellow;
        else
            bala.GetComponent<Renderer>().material.color = Color.white;

        GameManager.IncNumBalas();
    }
}
