using Unity.VisualScripting;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    private CollectableManager collectableManager;
    private AudioSource audioSource;
    public AudioClip appleClip;
    public int value;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collectableManager = FindAnyObjectByType<CollectableManager>();
        audioSource = GetComponent<AudioSource>();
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
                audioSource.pitch = Random.Range(0.8f, 1.2f);
                audioSource.PlayOneShot(appleClip);
                gameObject.GetComponent<SpriteRenderer>().enabled = false;
                gameObject.GetComponent<CircleCollider2D>().enabled = false;
                collectableManager.apples += value;
                Invoke(nameof(DeleteObject), 1.5f);
            }
            else if (gameObject.tag == "other")
            {
                
            }
        }
    }

    void DeleteObject()
    {
        Destroy(gameObject);
    }
}
