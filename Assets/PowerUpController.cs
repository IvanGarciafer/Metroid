using UnityEngine;

public class PowerUpController : MonoBehaviour
{

    DatosJuego datosJuego;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        datosJuego = FindFirstObjectByType<DatosJuego>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player")) // si el personaje colisiona con el jugador
        {
            Destroy(gameObject); // destruir el objeto del power-up
            datosJuego.incrementarPuntuacion(10); // incrementar la puntuación del jugador en 10 puntos
            // ver puntuacion
            Debug.Log("Puntuación actual: " + datosJuego.puntuacion);
            datosJuego.actualizarpuntos(datosJuego.puntuacion); // actualizar la puntuación en la interfaz de usuario
        }
    }
}
