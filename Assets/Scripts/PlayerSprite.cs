using UnityEngine;

public class PlayerSprite : MonoBehaviour
{
    private PlayerController controller;
    private Vector2 moveValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = FindAnyObjectByType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
        moveValue = controller.moveValue;
        
        if (moveValue.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            transform.localPosition = new Vector3(-0.4f, 0, 0);
        }
        else if (moveValue.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            transform.localPosition = new Vector3(0.4f, 0, 0);
        }
    }
}
