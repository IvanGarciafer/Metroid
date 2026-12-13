using UnityEngine;

public class PowerUpController : MonoBehaviour
{

    DatosJuego datosJuego;
    private bool recogido = false;
    public AudioClip sonidoPowerUp;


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
        if (recogido) return; // evita que cuente dos veces si el trigger salta repetido
        if (collision.gameObject.CompareTag("Player")) // si el personaje colisiona con el jugador
        {
            // dentro del if, antes del Destroy
            AudioSource.PlayClipAtPoint(sonidoPowerUp, Camera.main.transform.position);
            Destroy(gameObject); // destruir el objeto del power-up
            datosJuego.incrementarPuntuacion(10); // incrementar la puntuación del jugador en 10 puntos
            // ver puntuacion
            Debug.Log("Puntuación actual: " + datosJuego.puntuacion);
            datosJuego.powerupRecogido();
        }
    }
}
