using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    private Camera cam;
    Vector3 startPos;
    public float parallaxValue;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = cam.transform.position *  parallaxValue;
        pos.z = startPos.z;
        transform.position = startPos + pos;
    }
}
