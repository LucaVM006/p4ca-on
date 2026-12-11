using UnityEngine;

public class Canyon5 : MonoBehaviour
{
    GameObject cruceta;

    void Start()
    {
        cruceta = GameObject.Find("Cruceta");
    }

    void Update()
    {
        transform.LookAt(cruceta.transform);
    }
}
