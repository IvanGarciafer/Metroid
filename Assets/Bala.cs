using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 10f;

    public void Disparar(int dir)
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(dir * velocidad, 0);
        Destroy(gameObject, 2f); // Destruye la bala después de 2 segundos para evitar que se acumulen en la escena
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Choca con: " + other.gameObject.name + " | Tag: " + other.gameObject.tag);

        if (other.gameObject.CompareTag("enemy"))
        {
            Destroy(other.gameObject);
        }
        Destroy(gameObject);
    }

}