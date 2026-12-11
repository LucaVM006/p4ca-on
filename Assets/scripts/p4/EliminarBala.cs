using UnityEngine;

public class EliminarBala : MonoBehaviour
{
    GameObject[] balas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void OnMouseDown()
    {
        balas = GameObject.FindGameObjectsWithTag("bala");

        for (int i = 0; i < balas.Length; i++)
        {
            Destroy(balas[i]);
        }

        GameManager.ResetearBalas();
    }
}
