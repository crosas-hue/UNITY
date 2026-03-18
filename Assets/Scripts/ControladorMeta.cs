using UnityEngine;
using UnityEngine.SceneManagement; // Importante para cambiar de escena

public class ControladorMeta : MonoBehaviour
{
    // Se activa cuando algo entra en el sensor (Trigger)
    private void OnTriggerEnter2D(Collider2D otro)
    {
        // Si el objeto que entra tiene el Tag "Player"
        if (otro.CompareTag("Jugador"))
        {
            Debug.Log("¡Nivel Completado!");
            // Aquí pon el nombre EXACTO de tu escena de victoria
            SceneManager.LoadScene("EscenaVictoria");
        }
    }
}