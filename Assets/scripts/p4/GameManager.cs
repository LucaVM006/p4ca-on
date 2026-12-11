using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    static public GameObject numBalasText5;
    static int numBalas = 0;
    public GameObject prefabDiana;
    public GameObject[] posicionesDianas;

    void Start()
    {
        numBalasText5 = GameObject.Find("numBalasText");
        CrearDiana();
    }
    void Update()
    {

    }

    static public void ResetearBalas()
    {
        numBalas = 0;
        TextMeshProUGUI textoTMP = numBalasText5.GetComponent<TextMeshProUGUI>();
        textoTMP.text = "Balas: " + numBalas.ToString();
    }

    static public void IncNumBalas()
    {
        numBalas++;
        TextMeshProUGUI textoTMP = numBalasText5.GetComponent<TextMeshProUGUI>();
        textoTMP.text = "Balas: " + numBalas.ToString();
    }

    public void CrearDiana()
    {
        int posicion = Random.Range(0, posicionesDianas.Length);
        Instantiate(prefabDiana, posicionesDianas[posicion].transform.position, prefabDiana.transform.rotation);
    }
}