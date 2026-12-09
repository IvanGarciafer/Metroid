using UnityEngine;
using UnityEngine.SceneManagement;

public class DatosJuego : MonoBehaviour
{
    public int vidas = 3;
    public int puntuacion;

    public HUDController hudController; // referencia al objeto HUDController para actualizar la interfaz de usuario


    private int tiempoRestante = 60; // tiempo restante en segundos


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puntuacion = 0;
        hudController = FindFirstObjectByType<HUDController>();
        hudController.SetVidas(vidas); // actualizar las vidas en la interfaz de usuario
        hudController.SetPuntuacion(GameObject.FindGameObjectsWithTag("powerup").Length); // actualizar la puntuación en la interfaz de usuario
        hudController.SetTiempo(tiempoRestante); // actualizar el tiempo en la interfaz de usuario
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

    public void actualizarpuntos(int puntos)
    {
       hudController.SetPuntuacion(puntos); // actualizar la puntuación en la interfaz de usuario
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
