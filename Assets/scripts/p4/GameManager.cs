using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    static public GameObject numBalasText;
    static int numBalas = 0;
    public GameObject prefabDiana;
    public GameObject[] posicionesDianas;

    void Start()
    {
        numBalasText = GameObject.Find("numBalasText");
        CrearDiana();
    }
    void Update()
    {

    }
    
    static public void ResetearBalas()
    {
        numBalas = 0;
        TextMeshProUGUI textoTMP = numBalasText.GetComponent<TextMeshProUGUI>();
        textoTMP.text = numBalas.ToString();
    }
    
    static public void IncNumBalas()
    {
        numBalas++;
        TextMeshProUGUI textoTMP = numBalasText.GetComponent<TextMeshProUGUI>();
        textoTMP.text = numBalas.ToString();
    }

    public void CrearDiana()
    {
        int posicion = Random.Range(0, posicionesDianas.Length);
        Instantiate(prefabDiana, posicionesDianas[posicion].transform.position,prefabDiana.transform.rotation);
    }
}