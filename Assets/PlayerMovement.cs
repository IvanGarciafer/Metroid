using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public AudioClip sonidoSalto;
    public AudioClip sonidoDisparo;
    public AudioClip sonidoGolpe;
    private AudioSource audioSource;
    private Animator animator;
    [SerializeField] private float speed = 5f; // velocidad del personaje
    private int direccion; // direccion del personaje

    [SerializeField] private float jumpForce = 5f; // fuerza del salto

    private Rigidbody2D rb; // referencia al componente Rigidbody2D del personaje

    private SpriteRenderer spriteRenderer; // referencia al componente SpriteRenderer del personaje

    private Collider2D col; // referencia al componente Collider2D del personaje

    public GameObject GameOverUI; // referencia al objeto Game Over UI para mostrarlo cuando el jugador pierda todas sus vidas


    private bool hacerVulnerable = false; // variable para controlar si el personaje es vulnerable o no

    public DatosJuego datosJuego; // referencia al script DatosJuego para acceder a las vidas y puntuación del jugador

    public GameObject balaPrefab; // prefab de la bala que el personaje disparará 
    void Awake() // se llama cuando el script se carga por primera vez solo los componentes que se encuentran en el mismo GameObject pueden ser accedidos
    {
        rb = GetComponent<Rigidbody2D>(); // obtener referencia al componente Rigidbody2D del personaje
        col = GetComponent<Collider2D>(); // obtener referencia al componente Collider2D del personaje
        animator = GetComponentInChildren<Animator>(); // obtener referencia al componente Animator del hijo del personaje
        audioSource = GetComponent<AudioSource>(); // obtener referencia al componente AudioSource del personaje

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
                audioSource.PlayOneShot(sonidoSalto);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); // aplicar fuerza hacia arriba para saltar
            }
            if (teclado.fKey.wasPressedThisFrame)
            {
                audioSource.PlayOneShot(sonidoDisparo);
                int dir = spriteRenderer.flipX ? -1 : 1; // -1 si mira a la izquierda, 1 si mira a la derecha
                Vector3 pos = transform.position + new Vector3(dir * 0.5f, 0, 0); // aparece un poco por delante
                GameObject bala = Instantiate(balaPrefab, pos, Quaternion.identity);
                bala.GetComponent<Bala>().Disparar(dir);
                animator.SetTrigger("Disparar"); // ← añadir

            }

        }

        return direccion;


    }

    public void decrementarVidas()
    {
        if (!hacerVulnerable) // si el personaje no es vulnerable
        {
            audioSource.PlayOneShot(sonidoGolpe);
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

    void finDeJuego()
    {
        datosJuego.hudController.SetPuntosFinales(datosJuego.puntuacion);  // actualizar la puntuación final en la interfaz de usuario
        GameOverUI.SetActive(true); // mostrar el objeto Game Over UI
        Time.timeScale = 0f; // pausar el juego
    }

}



