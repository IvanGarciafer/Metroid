using UnityEngine;
using UnityEngine.SceneManagement;

public class DatosJuego : MonoBehaviour
{
    public int vidas = 3;
    public int puntuacion;

    public HUDController hudController; // referencia al objeto HUDController para actualizar la interfaz de usuario


    private int tiempoRestante = 60; // tiempo restante en segundos
    private int powerupsRestantes;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f; // asegurarse de que el tiempo del juego esté en 1 al iniciar la escena
        puntuacion = 0;
        hudController = FindFirstObjectByType<HUDController>();
        hudController.SetVidas(vidas); // actualizar las vidas en la interfaz de usuario
        Debug.Log("Powerups encontrados: " + powerupsRestantes);
       powerupsRestantes = GameObject.FindGameObjectsWithTag("powerup").Length;
        hudController.SetPuntuacion(powerupsRestantes); // ← añadir
        hudController.SetTiempo(tiempoRestante); // actualizar el tiempo en la interfaz de usuario
        InvokeRepeating(nameof(actualizarTiempo), 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void incrementarPuntuacion(int puntos)
    {
        puntuacion += puntos;
        Debug.Log("Puntuación actual: " + puntuacion);
         
    }
public void powerupRecogido()
{
    powerupsRestantes--;
    hudController.SetPuntuacion(powerupsRestantes);

    if (powerupsRestantes <= 0)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // carga el siguiente nivel
    }
}

    public void actualizarVidas(int vidas)
    {
        
        hudController.SetVidas(vidas); // actualizar las vidas en la interfaz de usuario
    }

    public void actualizarTiempo()
    {
    tiempoRestante--;
    hudController.SetTiempo(tiempoRestante);

    if (tiempoRestante <= 0){
        CancelInvoke(nameof(actualizarTiempo)); // detener la invocación repetida si el tiempo llega a cero
        SceneManager.LoadScene("Creditos"); // cargar la escena de Game Over
    }
       
    }

 

    
}
