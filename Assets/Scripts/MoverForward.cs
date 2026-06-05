using UnityEngine;

public class MoverForward : MonoBehaviour
{
    public float speed = 10.0f;

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Dragon"))
        {
            Destroy(gameObject); // se destruye al tocar al dragón
        }
    }
}
