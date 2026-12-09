using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private string nombre; // nombre del personaje

    [SerializeField] private float velocidad = 5f; // velocidad del personaje
    private bool movimiendoAFin;
    private Vector3 posInicial,destino; // posición inicial del personaje
    public Vector3 posFinal; // posición final del personaje

    SpriteRenderer spriteRenderer; // referencia al componente SpriteRenderer del personaje

    DatosJuego datosJuego; // referencia al script DatosJuego para acceder a las vidas y puntuación del jugador

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(); // obtener referencia al componente SpriteRenderer del hijo del personaje
        posInicial = transform.position; // guardar la posición inicial del personaje
        movimiendoAFin = true; // establecer el movimiento hacia el final como verdadero
        datosJuego = FindFirstObjectByType<DatosJuego>();
    }
    

    // Update is called once per frame
    void Update()
    {
        destino= movimiendoAFin ? posFinal : posInicial; // establecer la posición final o inicial según corresponda
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime); // mover el personaje hacia la posición final o inicial según corresponda

        if(transform.position == posFinal) // si el personaje ha llegado a la posición final o inicial
        {
          movimiendoAFin = false; // establecer el movimiento hacia el final como falso
        }else if (transform.position == posInicial) // si el personaje ha llegado a la posición final o inicial
        {
          movimiendoAFin = true; // establecer el movimiento hacia el final como verdadero
        }



    }

    void FixedUpdate()
    {
        if (movimiendoAFin) // si el personaje se está moviendo hacia la posición final
        {
            spriteRenderer.flipX = false; // no voltear el sprite del personaje
        }
        else // si el personaje se está moviendo hacia la posición inicial
        {
            spriteRenderer.flipX = true; // voltear el sprite del personaje
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
       if(collision.gameObject.CompareTag("Player")) // si el personaje colisiona con el jugador
       {
            collision.gameObject.GetComponent<PlayerMovement>().decrementarVidas(); // decrementar la cantidad de vidas del jugador
            
       }
    }
}
