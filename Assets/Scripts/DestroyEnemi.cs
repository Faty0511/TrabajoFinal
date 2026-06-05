using UnityEngine;

public class DestroyEnemi : MonoBehaviour
{
    private float topSup= 500f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.position.z > topSup)
        {
            Destroy(gameObject);
        }
    }
}
