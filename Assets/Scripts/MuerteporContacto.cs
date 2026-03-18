using UnityEngine;
using UnityEngine.SceneManagement;

public class MuerteporContacto : MonoBehaviour
{
    // Se ejecuta cuando el enemigo toca al jugador
    void OnTriggerEnter2D(Collider2D otro)
    {
        // Buscamos el script ProvaQuadrat en el objeto que hemos tocado
        ProvaQuadrat scriptJugador = otro.GetComponent<ProvaQuadrat>();

        // Si el objeto tiene ese script O se llama "Jugador"
        if (scriptJugador != null || otro.gameObject.name == "Jugador")
        {
            Debug.Log("¡Te ha tocado el enemigo!");

            // Si el script existe, le quitamos vida
            if (scriptJugador != null)
            {
                scriptJugador.QuitarVida();
            }

            // Opcional: Destruir al enemigo al tocarte para que no te quite todas las vidas de golpe
            Destroy(gameObject);
        }
    }
}