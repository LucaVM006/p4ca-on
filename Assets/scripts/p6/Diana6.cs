using UnityEngine;

public class Diana6 : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "bala")
        {
            Destroy(collision.gameObject);
            GameManager6.Acierto();
            GameManager6 gm = GameObject.Find("GameManager6").GetComponent<GameManager6>();
            gm.CrearDiana();
            gm.AñadirTiempo(gm.tiempoExtra);
            Destroy(gameObject);
            GameManager6.IncNumDianas();
        }
    }
}
