using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;
    public Vector3 rotationSpeed = new Vector3(10f, 0f, 0f);
    public float blinkInterval = 2f;
    private float blinkTimer = 0f;
    void Start()
    {
        transform.position = new Vector3(3, 4, 1);
        transform.localScale = Vector3.one * 1.3f;
        
        Material material = Renderer.material;
        
        material.color = new Color(0.5f, 1.0f, 0.3f, 0.4f);
    }
    
    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);

        blinkTimer += Time.deltaTime;

        if (blinkTimer >= blinkInterval)
        {
            Renderer.enabled = !Renderer.enabled;

            if (Renderer.enabled)
            {
                Renderer.material.color = new Color(
                    Random.Range(0f, 1f),
                    Random.Range(0f, 1f),
                    Random.Range(0f, 1f),
                    1f
                );
            }

            blinkTimer = 0f;
        }
    }
}   
