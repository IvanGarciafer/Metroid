using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{

    public TextMeshProUGUI vidasText; // referencia al componente TextMesh para mostrar las vidas del jugador
    public TextMeshProUGUI puntuacionText; // referencia al componente TextMesh para mostrar la puntuación

    public TextMeshProUGUI PuntosFinal; // referencia al script PuntosFinales para mostrar la puntuación final del jugador al final del juego

    public Image[] iconosVidas; // referencia a los iconos de las vidas del jugador

    public TextMeshProUGUI tiempoText; // referencia al componente TextMesh para mostrar el mensaje de fin de juego
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetPuntosFinales(int puntos)
{
    PuntosFinal.text = "Puntuación final: " + puntos;
}
   

public void SetVidas(int vidas)
{
    for (int i = 0; i < iconosVidas.Length; i++)
    {
        iconosVidas[i].enabled = i < vidas; // muestra solo tantos corazones como vidas
    }
}

    public void SetPuntuacion(int puntuacion) // función para actualizar el texto de la puntuación del jugador
    {
        puntuacionText.text = "Puntuación: " + puntuacion.ToString(); // actualizar el texto de la puntuación del jugador
    }

    public void SetTiempo(int tiempo) // función para actualizar el texto del tiempo
    {
        int min = tiempo/60;
        int seg = tiempo % 60;
        tiempoText.text = min.ToString("00") + ":" + seg.ToString("00");
    }
}
