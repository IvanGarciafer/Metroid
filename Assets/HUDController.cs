using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{

    public TextMeshProUGUI vidasText; // referencia al componente TextMesh para mostrar las vidas del jugador
    public TextMeshProUGUI puntuacionText; // referencia al componente TextMesh para mostrar la puntuación

    public TextMeshProUGUI tiempoText; // referencia al componente TextMesh para mostrar el mensaje de fin de juego
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetVidas(int vidas) // función para actualizar el texto de las vidas del jugador
    {
        vidasText.text = "Vidas: " + vidas.ToString(); // actualizar el texto de las vidas del jugador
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
