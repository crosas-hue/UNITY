using UnityEngine;

public class Generador : MonoBehaviour
{
    // 1. VARIABLES: Contenedores para datos (Página 3)
    public GameObject enemigoPrefab;
    float cronometro = 0f;

    // 2. UPDATE: Se ejecuta todo el rato
    void Update()
    {
        cronometro = cronometro + Time.deltaTime;

        // 3. CONDICIONAL (Página 4)
        if (cronometro >= 2f)
        {
            CrearEnemigo(); // Llamamos a la función
            cronometro = 0f;
        }
    }

    // 4. DEFINICIÓN DE LA FUNCIÓN (Página 6)
    // Aquí explicamos QUÉ es CrearEnemigo
    void CrearEnemigo()
    {
        float xAleatoria = Random.Range(-20f, 20f);
        Vector3 posicion = new Vector3(xAleatoria, 25f, 0f);
        Instantiate(enemigoPrefab, posicion, Quaternion.identity);
    }
}
