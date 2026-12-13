using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip[]  clips;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        clips = Resources.LoadAll<AudioClip>("Music");
        audioSource = GetComponent<AudioSource>();
        
        audioSource.clip = clips[Random.Range(0, clips.Length)];
        audioSource.Play();
        Invoke("OnAudioFinished", audioSource.clip.length);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnAudioFinished()
    {
        audioSource.clip = clips[Random.Range(0, clips.Length)];
        audioSource.Play();
        Invoke("OnAudioFinished", audioSource.clip.length);
    }
}
