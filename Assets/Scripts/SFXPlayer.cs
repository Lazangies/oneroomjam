using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    
    public float minPitch = 0.8f;
    public float maxPitch = 1.2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip)
    {
        Debug.Log(clip.name);
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        Debug.Log(audioSource.pitch);
        audioSource.PlayOneShot(clip);
    }
}
