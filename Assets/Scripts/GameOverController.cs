using UnityEngine;

public class GameOverController : MonoBehaviour
{
    public GameObject gameOverCanvas; // referencia al Canvas

    void Start()
    {
        gameOverCanvas.SetActive(false); // aseguramos que esté oculto al inicio
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemigo")) // asegúrate que tus enemigos tengan esta Tag
        {
            gameOverCanvas.SetActive(true); // muestra el Canvas
            Time.timeScale = 0f;            // detiene el juego
        }
    }
}

