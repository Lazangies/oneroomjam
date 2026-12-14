using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private TimeTrialManager timeTrialManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeTrialManager = transform.parent.GetComponent<TimeTrialManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && timeTrialManager.running)
        {
            timeTrialManager.StopRace();
        }
    }
}
