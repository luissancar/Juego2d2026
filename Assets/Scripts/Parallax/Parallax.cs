using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Range(0f, 1f)]
    public float efectoParallax = 0.2f; // más bajo = se mueve menos que la cámara

    private Transform camara;
    private Vector3 ultimaPosicionCamara;

    void Start()
    {
        camara = Camera.main.transform;
        ultimaPosicionCamara = camara.position;
    }

    void LateUpdate()
    {
        Vector3 movimientoFondo = camara.position - ultimaPosicionCamara;
        transform.position += new Vector3(
            movimientoFondo.x * efectoParallax,
            movimientoFondo.y * efectoParallax,
            0
        );
        ultimaPosicionCamara = camara.position;
    }
}
