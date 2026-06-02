using UnityEngine;

public class PlayeController : MonoBehaviour
{
    public float horizontalInput;
    public float speed = 10.0f;
    public GameObject projectilePrefab; // ← Aquí conectaremos tu Magic fire 2

    void Update()
    {
        // Movimiento horizontal
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * Time.deltaTime * speed * horizontalInput);

        // Disparo al presionar espacio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}
