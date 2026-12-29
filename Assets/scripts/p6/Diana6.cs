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
            GameObject.Find("GameManager6").GetComponent<GameManager6>().CrearDiana();
            GameObject.Find("GameManager6").GetComponent<GameManager6>().AñadirTiempo(3);
            Destroy(gameObject);
            GameManager6.IncNumDianas();
        }
    }
}
