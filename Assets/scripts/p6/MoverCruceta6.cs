using UnityEngine;

public class MoverCruceta6 : MonoBehaviour
{
    public float velocidad = 5;
    public float limiteIzquierdo = -6;
    public float limiteDerecho = 6;
    public float limiteInferior = 1;
    public float limiteSuperior = 8;

    float posicionZ;

    void Start()
    {
        posicionZ = transform.position.z;
    }

    void Update()
    {
        if (GameManager6.partidaTerminada)
        {
            return;
        }

        float movimientoX = 0;
        float movimientoY = 0;

        if (Input.GetKey(KeyCode.A))
            movimientoX = -velocidad * Time.deltaTime;

        if (Input.GetKey(KeyCode.D))
            movimientoX = velocidad * Time.deltaTime;

        if (Input.GetKey(KeyCode.W))
            movimientoY = velocidad * Time.deltaTime;

        if (Input.GetKey(KeyCode.S))
            movimientoY = -velocidad * Time.deltaTime;

        float nuevaX = transform.position.x + movimientoX;
        float nuevaY = transform.position.y + movimientoY;

        nuevaX = Mathf.Clamp(nuevaX, limiteIzquierdo, limiteDerecho);
        nuevaY = Mathf.Clamp(nuevaY, limiteInferior, limiteSuperior);

        transform.position = new Vector3(nuevaX, nuevaY, posicionZ);
    }
}
