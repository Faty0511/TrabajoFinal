using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] prefabsEnemigos;   // lista de prefabs de enemigos
    public Transform dragon;               // referencia al dragón
    public float tiempoEntreGeneraciones = 2.0f;
    public float velocidadEnemigo = 5f;

    // límites del área frente al dragón
    public float anchoArea = 20f;   // dispersión lateral
    public float distanciaMinima = 30f; // distancia desde el dragón
    public float distanciaMaxima = 50f; // distancia máxima de aparición

    void Start()
    {
        InvokeRepeating(nameof(GenerarUnEnemigo), 1f, tiempoEntreGeneraciones);
    }

    void GenerarUnEnemigo()
    {
        if (prefabsEnemigos.Length == 0 || dragon == null) return;

        int indiceAleatorio = Random.Range(0, prefabsEnemigos.Length);
        GameObject enemigoElegido = prefabsEnemigos[indiceAleatorio];

        // calcular posición frente al dragón
        Vector3 direccionFrente = dragon.forward; // dirección hacia adelante del dragón
        float distancia = Random.Range(distanciaMinima, distanciaMaxima);
        float desplazamientoLateral = Random.Range(-anchoArea, anchoArea);

        // posición base frente al dragón
        Vector3 posicionGeneracion = dragon.position + direccionFrente * distancia;
        posicionGeneracion.x += desplazamientoLateral;

        // ajustar altura al terreno
        float alturaTerreno = Terrain.activeTerrain.SampleHeight(posicionGeneracion);
        posicionGeneracion.y = alturaTerreno + 1f;

        // instanciar enemigo
        GameObject enemigo = Instantiate(enemigoElegido, posicionGeneracion, enemigoElegido.transform.rotation);

        // movimiento hacia el dragón
        enemigo.AddComponent<MovimientoHaciaDragon>().Configurar(dragon, velocidadEnemigo);
    }
}

public class MovimientoHaciaDragon : MonoBehaviour
{
    private Transform objetivo;
    private float velocidad;

    public void Configurar(Transform destino, float vel)
    {
        objetivo = destino;
        velocidad = vel;
    }

    void Update()
    {
        if (objetivo == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            objetivo.position,
            velocidad * Time.deltaTime
        );

        transform.LookAt(objetivo);
    }
}
