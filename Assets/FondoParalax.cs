using UnityEngine;

public class FondoParalax : MonoBehaviour
{

    public float cantidadParallax; // cantidad de parallax que se aplicará al fondo

    public Transform camara; // referencia a la cámara principal del juego

    private Vector3 ultimaPosicionCamara; // posición de la cámara en el último frame


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = Camera.main.transform; // obtener referencia a la cámara principal del juego
        ultimaPosicionCamara = camara.position; // guardar la posición inicial de la cámara
    }

    // Update is called once per frame
    void LateUpdate()
    {

        Vector3 movimientoFondo = camara.position - ultimaPosicionCamara; // calcular el movimiento del fondo en función de la posición de la cámara
        transform.position += new Vector3(movimientoFondo.x * cantidadParallax, movimientoFondo.y * cantidadParallax, 0); // mover el fondo en función de la posición de la cámara y la cantidad de parallax
        ultimaPosicionCamara = camara.position; // actualizar la posición de la cámara para el próximo frame
    }
}
