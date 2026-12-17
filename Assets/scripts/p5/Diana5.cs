using UnityEngine;

public class Diana5 : MonoBehaviour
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
            GameObject.Find("GameManager5").GetComponent<GameManager5>().CrearDiana();
            Destroy(gameObject);
            GameManager5.IncNumDianas();
        }
    }
}
