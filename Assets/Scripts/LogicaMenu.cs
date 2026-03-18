using UnityEngine;
using UnityEngine.SceneManagement; // Esto es lo que permite cambiar de escena

public class LogicaMenu : MonoBehaviour
{
    public void JugarPartida()
    {
        SceneManager.LoadScene("Nivel1");
    }
}