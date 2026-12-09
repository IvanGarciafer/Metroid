using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnBotonJugar()
    {
        //escena que se carga al pulsar Jugar
        SceneManager.LoadScene("Level1");
    }
    public void OnBotonMenu()
    {
        //escena que se carga al pulsar Menú ( en Créditos)
        SceneManager.LoadScene("Menu");
    }
    public void OnBotonCreditos()
    {
        //escena que se carga al pulsar Créditos en la escena MenuPrincipal
        SceneManager.LoadScene("Creditos");
    }
    public void OnBotonSalir()
    {
        //ejecución para el botón SALIR
        Application.Quit();
    }
}
