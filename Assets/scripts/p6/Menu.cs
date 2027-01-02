using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject menu;
    public GameObject creditos;
    public TextMeshProUGUI dificultad;

    public static bool dificil = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dificil = false;
        dificultad.text = "DIFICULTAD: FACIL";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Jugar()
    {
        SceneManager.LoadScene("p6");
    }

    public void Creditos()
    {
        menu.SetActive(false);
        creditos.SetActive(true);
    }

    public void Cerrar()
    {
        creditos.SetActive(false);
        menu.SetActive(true);
    }

    public void Dificultad()
    {
        dificil = !dificil;
        if (dificil)
        {
            dificultad.text = "DIFICULTAD: DIFICIL";
        }
        else
        {
            dificultad.text = "DIFICULTAD: FACIL";
        }
    }

    public void Salir()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
            Application.Quit();
    }
}
