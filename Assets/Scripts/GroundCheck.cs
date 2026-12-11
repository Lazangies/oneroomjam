using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public bool isGrounded;
    //public bool jumped;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log("ontrigenter");
        if (other.tag == "Ground")
        {
            Debug.Log("grounded");
            isGrounded = true;
            //jumped = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("ontrigexit");
        if (other.tag == "Ground")
        {
            Debug.Log("ungrounded");
            isGrounded = false;
        }
    }
}
