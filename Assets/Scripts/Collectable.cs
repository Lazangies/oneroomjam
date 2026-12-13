using Unity.VisualScripting;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    private CollectableManager collectableManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collectableManager = FindAnyObjectByType<CollectableManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (gameObject.tag == "Apple")
            {
                collectableManager.apples++;
                Destroy(gameObject);
            }
            else if (gameObject.tag == "other")
            {
                
            }
        }
    }
}
