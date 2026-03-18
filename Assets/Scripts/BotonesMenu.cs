using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesMenu : MonoBehaviour
{
    // Esta función la usaremos en el botón de Victoria y en el de Game Over
    public void ReiniciarJuego()
    {
        SceneManager.LoadScene("Nivel1");
    }
}
