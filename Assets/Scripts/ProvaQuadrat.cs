using UnityEngine;
using UnityEngine.UI; // Necesario para el marcador de vidas
using UnityEngine.SceneManagement; // NUEVO: Necesario para cambiar de escena

public class ProvaQuadrat : MonoBehaviour
{
    // PROPIETATS EXISTENTS
    public float velocitat = 10f;
    public float forcaSalt = 1f;
    public float velocitatsSalt = 12f;
    public float horitzontalVelocity = 1f;
    public float verticalVelocity = 1f;
    public Rigidbody2D rb;
    public int salts = 0;

    // --- NUEVAS VARIABLES PARA EL ARMA Y VIDAS ---
    public GameObject balazoPrefab;
    public Transform puntoDisparo;
    public int vidas = 3;
    public Text marcadorVidas;

    void Start()
    {
        // Si rb es None en el Inspector, esto intentará buscarlo automáticamente
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        ActualizarUI();
    }

    void Update()
    {
        MouSetmanal();
    }

    void MouSetmanal()
    {
        float hInput = Input.GetAxis("Horizontal");
        horitzontalVelocity = hInput * velocitat;
        verticalVelocity = rb.linearVelocity.y;

        // Lógica de Doble Salto
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (salts == 0)
            {
                verticalVelocity = velocitatsSalt;
                salts = 1;
            }
            else if (salts == 1)
            {
                verticalVelocity = velocitatsSalt;
                salts = 2;
            }
        }

        // NUEVA LÓGICA DE DISPARO
        if (Input.GetKeyDown(KeyCode.F))
        {
            Instantiate(balazoPrefab, puntoDisparo.position, puntoDisparo.rotation);
        }

        rb.linearVelocity = new Vector2(horitzontalVelocity, verticalVelocity);
    }

    // FUNCIÓN PARA QUITAR VIDA (Llamar desde el enemigo)
    public void QuitarVida()
    {
        vidas--;
        ActualizarUI();

        if (vidas <= 0)
        {
            // CAMBIO AQUÍ: En lugar de parar el editor, cargamos la escena de perder
            SceneManager.LoadScene("EscenaGameOver");
        }
    }

    void ActualizarUI()
    {
        if (marcadorVidas != null)
        {
            marcadorVidas.text = "Vidas: " + vidas;
        }
    }

    void OnCollisionEnter2D(Collision2D collision2d)
    {
        if (collision2d.gameObject.tag == "Ground")
        {
            salts = 0;
        }
    }
}