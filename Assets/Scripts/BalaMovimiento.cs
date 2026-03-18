using UnityEngine;
using UnityEngine.SceneManagement;

public class BalaMovimiento : MonoBehaviour
{
    public float velocidad = 20f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = transform.right * velocidad;
        }
        Destroy(gameObject, 3f); // Se destruye a los 3 segundos
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        // Si choca con el triángulo
        if (otro.CompareTag("Enemigo"))
        {
            Destroy(otro.gameObject); // Borra triángulo
            Destroy(gameObject);      // Borra bala
        }
    }
}