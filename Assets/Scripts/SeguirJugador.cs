using UnityEngine;

public class SeguirJugador : MonoBehaviour
{
    public Transform objetivo; // Aquí arrastraremos al "Jugador"
    public float velocidad = 3f;

    void Update()
    {
        if (objetivo != null)
        {
            // El triángulo se mueve hacia la posición del jugador
            transform.position = Vector2.MoveTowards(transform.position, objetivo.position, velocidad * Time.deltaTime);
        }
    }
}