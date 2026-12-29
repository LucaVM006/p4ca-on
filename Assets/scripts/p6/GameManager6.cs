using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager6 : MonoBehaviour
{
    static public Slider sliderPotencia;
    static public GameObject numBalasText;
    static public GameObject numDianasText;
    static public GameObject numPotenciaText;
    static public GameObject temporizadorText;
    public GameObject panelResultados;
    public TextMeshProUGUI textoDianasFinal;
    public TextMeshProUGUI textoBalasFinal;
    public TextMeshProUGUI textoPrecisionFinal;
    public TextMeshProUGUI textoResultadoFinal;
    static public bool partidaTerminada = false;
    static int numBalas = 0;
    static int numDianas = 0;
    public GameObject prefabDiana;
    public GameObject dianaActual;
    float limiteIzquierdo = -6;
    float limiteDerecho = 6;
    float limiteInferior = 1;
    float limiteSuperior = 8;
    float posicionZ = 8;
    float tiempoInicial = 20;
    float tiempoExtra = 3;
    float tiempoRestante;

    void Start()
    {
        partidaTerminada = false;
        numBalasText = GameObject.Find("numBalasText");
        numDianasText = GameObject.Find("numDianasText");
        numPotenciaText = GameObject.Find("numPotenciaText");
        temporizadorText = GameObject.Find("temporizadorText");
        sliderPotencia = GameObject.Find("sliderPotencia").GetComponent<Slider>();
        tiempoRestante = tiempoInicial;
        ActualizarTemporizador();
        CalculoPotencia(0);
        CrearDiana();
    }
    void Update()
    {
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;

            if (tiempoRestante < 0)
            {
                tiempoRestante = 0;
            }

            ActualizarTemporizador();
        }
        else
        {
            TerminarPartida();
        }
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
        float x = Random.Range(limiteIzquierdo, limiteDerecho);
        float y = Random.Range(limiteInferior, limiteSuperior);
        Vector3 posicion = new Vector3(x, y, posicionZ);
        dianaActual = Instantiate(prefabDiana, posicion, prefabDiana.transform.rotation);
    }

    static public void CalculoPotencia(float potencia)
    {
        TextMeshProUGUI textoTMP = numPotenciaText.GetComponent<TextMeshProUGUI>();
        textoTMP.text = "Potencia: " + ((int)potencia).ToString();
        sliderPotencia.value = potencia;
    }

    public void AñadirTiempo(float segundos)
    {
        tiempoRestante += segundos;
        ActualizarTemporizador();
    }

    void ActualizarTemporizador()
    {
        TextMeshProUGUI textoTMP = temporizadorText.GetComponent<TextMeshProUGUI>();
        textoTMP.text = Mathf.CeilToInt(tiempoRestante).ToString();
    }
    public void TerminarPartida()
    {
        if (partidaTerminada)
        {
            return;
        }

        partidaTerminada = true;

        GameObject botonDisparo = GameObject.Find("botonDisparo");
        GameObject cruceta = GameObject.Find("Cruceta");
        botonDisparo.SetActive(false);
        cruceta.SetActive(false);

        if (dianaActual != null)
        {
            Destroy(dianaActual);
        }
        panelResultados.SetActive(true);

        textoDianasFinal.text = "Dianas: " + numDianas;
        textoBalasFinal.text = "Balas: " + numBalas;

        float precision = 0;

        if (numBalas > 0)
        {
            precision = (float)numDianas / numBalas * 100;
        }

        textoPrecisionFinal.text = "Acierto: " + ((int)precision).ToString() + "%";

        if (numDianas > 10 && precision > 50)
        {
            textoResultadoFinal.text = "VICTORIA";
        }
        else
        {
            textoResultadoFinal.text = "DERROTA";
        }
    }
}