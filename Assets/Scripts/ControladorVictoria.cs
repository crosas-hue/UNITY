using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorVictoria : MonoBehaviour
{
    // ¡Asegúrate de que diga PUBLIC aquí!
    public void VolverAJugar()
    {
        SceneManager.LoadScene("Nivel1");
    }
}