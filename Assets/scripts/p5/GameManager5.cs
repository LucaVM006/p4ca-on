using TMPro;
using UnityEngine;

public class GameManager5 : MonoBehaviour
{
    static public UnityEngine.UI.Slider sliderPotencia;
    static public GameObject numBalasText;
    static public GameObject numDianasText;
    static public GameObject numPotenciaText;
    static int numBalas = 0;
    static int numDianas = 0;
    public GameObject prefabDiana;
    public GameObject[] posicionesDianas;

    void Start()
    {
        numBalasText = GameObject.Find("numBalasText");
        numDianasText = GameObject.Find("numDianasText");
        numPotenciaText = GameObject.Find("numPotenciaText");
        sliderPotencia = GameObject.Find("sliderPotencia").GetComponent<UnityEngine.UI.Slider>();
        CalculoPotencia(0);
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
        textoTMP.text = "Balas: "+numBalas.ToString();
    }

    static public void IncNumDianas()
    {
        numDianas++;
        TextMeshProUGUI textoTMP = numDianasText.GetComponent<TextMeshProUGUI>();
        textoTMP.text = "Dianas: "+numDianas.ToString();
    }

    public void CrearDiana()
    {
        int posicion = Random.Range(0, posicionesDianas.Length);
        Instantiate(prefabDiana, posicionesDianas[posicion].transform.position, prefabDiana.transform.rotation);
    }

    static public void CalculoPotencia(float potencia)
    {
        TextMeshProUGUI textoTMP = numPotenciaText.GetComponent<TextMeshProUGUI>();
        textoTMP.text = "Potencia: " + ((int)potencia).ToString();

        sliderPotencia.value = potencia;
    }
}