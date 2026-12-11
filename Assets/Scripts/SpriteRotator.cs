using UnityEngine;
using UnityEngine.InputSystem;

public class SpriteRotator : MonoBehaviour
{
    Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorld = cam.ScreenToWorldPoint(screenPos);
        transform.up = mouseWorld - (Vector2)transform.position;
    }
}
