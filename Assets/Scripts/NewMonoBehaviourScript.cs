using UnityEngine;

public class LavaFlow : MonoBehaviour {
    
    public float speedX = 0.05f; 
public float speedY = 0.02f;
    private Renderer rend;

    void Start() {
        rend = GetComponent<Renderer>();
    }

    void Update() {
        float offsetX = Mathf.Sin(Time.time * speedX);
        float offsetY = Mathf.Cos(Time.time * speedY);
        rend.material.SetTextureOffset("_MainTex", new Vector2(offsetX, offsetY));
    }
}
