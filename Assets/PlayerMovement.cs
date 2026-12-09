using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private float speed = 5f; // velocidad del personaje
    private int direccion; // direccion del personaje

    [SerializeField] private float jumpForce = 5f; // fuerza del salto

    private Rigidbody2D rb; // referencia al componente Rigidbody2D del personaje

    private SpriteRenderer spriteRenderer; // referencia al componente SpriteRenderer del personaje

    private Collider2D col; // referencia al componente Collider2D del personaje


    private bool hacerVulnerable = false; // variable para controlar si el personaje es vulnerable o no

    public DatosJuego datosJuego; // referencia al script DatosJuego para acceder a las vidas y puntuación del jugador

    void Awake() // se llama cuando el script se carga por primera vez solo los componentes que se encuentran en el mismo GameObject pueden ser accedidos
    {
        rb = GetComponent<Rigidbody2D>(); // obtener referencia al componente Rigidbody2D del personaje
        col = GetComponent<Collider2D>(); // obtener referencia al componente Collider2D del personaje
        animator = GetComponentInChildren<Animator>();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // obtener referencia al componente SpriteRenderer del hijo del personaje
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        datosJuego = FindFirstObjectByType<DatosJuego>();
    }

    // Update is called once per frame
    void Update()
    {
        // obtener teclado actual
        float inputHorizontal = leerHorizontal(); // leer la entrada horizontal del teclado

        rb.linearVelocity = new Vector2(inputHorizontal * speed, rb.linearVelocity.y); // establecer la velocidad del personaje en el eje x

        animator.SetBool("Grounded", isGrounded());
        animator.SetBool("Running", direccion != 0);
    }

    


    bool isGrounded() // función para verificar si el personaje está en el suelo
    {
        // verificar si el personaje está tocando el tag "Ground" para determinar si está en el suelo
        Vector2 origen = new Vector2(col.bounds.center.x, col.bounds.min.y - 0.02f);
        RaycastHit2D hit = Physics2D.Raycast(origen, Vector2.down, 0.1f);
        if (hit.collider != null && hit.collider.CompareTag("Ground"))
        {
            return true; // el personaje está en el suelo
        }
        else
        {
            return false; // el personaje no está en el suelo
        }
    }

    float leerHorizontal() // función para leer la entrada horizontal del teclado
    {

        direccion = 0; // reiniciar la dirección a 0 al inicio de cada frame
        Keyboard teclado = Keyboard.current;

        if (teclado != null)
        {
            if (teclado.dKey.isPressed)
            {
                direccion = 1;
                spriteRenderer.flipX = false; // girar sprite hacia la derecha
            }
            if (teclado.aKey.isPressed)
            {
                direccion = -1;
                spriteRenderer.flipX = true; // girar sprite hacia la izquierda
            }
            if (teclado.spaceKey.wasPressedThisFrame && isGrounded())
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); // aplicar fuerza hacia arriba para saltar
            }

        }

        return direccion;


    }

      public void decrementarVidas()
    {
        if (!hacerVulnerable) // si el personaje no es vulnerable
        {
           
            datosJuego.vidas--; // decrementar la cantidad de vidas del jugador
            Debug.Log("Vidas restantes: " + datosJuego.vidas);
              spriteRenderer.color = Color.red; // cambiar el color del sprite a rojo para indicar que el personaje ha muerto
              hacerVulnerable = true; // establecer el personaje como vulnerable
            Invoke("HacerVulnerable", 1f); // llamar a la función H
            if (datosJuego.vidas <= 0) // si el personaje no tiene vidas restantes
            {
              
                finDeJuego(); // llamar a la función finDeJuego()
            }
            datosJuego.actualizarVidas(datosJuego.vidas); // actualizar las vidas en la interfaz de usuario

        }
    }

    public void HacerVulnerable()
    {
        hacerVulnerable = false; // establecer el personaje como no vulnerable
        spriteRenderer.color = Color.white; // cambiar el color del sprite a blanco para indicar que es vulnerable
    }

    void finDeJuego() // función para manejar el fin del juego
    {
        SceneManager.LoadScene("Creditos"); // cargar la escena de Game Over
    }
}



