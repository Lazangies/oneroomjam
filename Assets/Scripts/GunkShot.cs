using System;
using UnityEngine;

public class GunkShot : MonoBehaviour
{
    private Rigidbody2D rb;
    public float shotSpeed;
    public float maxSpeed;
    public float lifetime;
    
    public float turnSpeed = 720f;
    public float minSpeed = 0.1f;
    public AudioClip clip;
    private SFXPlayer sfxPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfxPlayer = GetComponent<SFXPlayer>();
        rb = GetComponent<Rigidbody2D>();
        Invoke("Delete", lifetime);
        rb.AddForce(transform.right * shotSpeed, ForceMode2D.Impulse);
        Debug.unityLogger.Log(clip.name);
        sfxPlayer.PlaySound(clip);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //rb.linearVelocity = shotSpeed * transform.right;
        
        

        Vector2 vel = rb.linearVelocity;
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);

        if (vel.sqrMagnitude > minSpeed * minSpeed)
        {
            float targetAngle = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
            float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, turnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newAngle);
        }
    }

    void Delete()
    {
        Destroy(gameObject);
    }
    
}
