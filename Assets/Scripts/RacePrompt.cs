using UnityEngine;

public class RacePrompt : MonoBehaviour
{
    private TimeTrialManager timeTrialManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NewTimeTrial(TimeTrialManager newTimeTrialManager)
    {
        timeTrialManager = newTimeTrialManager;
    }

    public void RaceStart()
    {
        timeTrialManager.StartCountdown();

    }

    public void RaceCancel()
    {
        timeTrialManager.racePrompt.SetActive(false);
        timeTrialManager.racePromptUp = false;
    }
}
