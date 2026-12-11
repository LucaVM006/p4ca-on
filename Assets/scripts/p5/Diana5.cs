using UnityEngine;

public class Diana5 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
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
