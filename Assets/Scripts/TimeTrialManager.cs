using System;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;

public class TimeTrialManager : MonoBehaviour
{
    private Collider2D startCollider;
    private Collider2D finishCollider;
    private GameObject player;
    private PlayerController playerController;
    private Rigidbody2D playerRB;
    private Transform startPoint;
    public GameObject racePrompt;
    private GameObject timer;
    private GameObject raceTimes;
    private TMP_Text timerText;
    private TMP_Text previousTimeText;
    private TMP_Text bestTimeText;
    private GameObject countdown;
    private GameObject resetPrompt;
    private InputAction resetAction;
    public bool running;
    public float currentTime;
    public float previousTime;
    public float bestTime = 0f;
    public bool racePromptUp;
    public bool countdownActive;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        playerRB = player.GetComponent<Rigidbody2D>();
        startCollider = GetComponent<Collider2D>();
        finishCollider = transform.Find("FinishPoint").GetComponent<Collider2D>();
        startPoint = transform.Find("StartPoint").transform;
        timer = GameObject.Find("Timer");
        timerText = timer.GetComponent<TMP_Text>();
        bestTimeText = GameObject.Find("BestTime").GetComponent<TMP_Text>();
        previousTimeText = GameObject.Find("PreviousTime").GetComponent<TMP_Text>();
        countdown = GameObject.Find("Countdown");
        racePrompt = GameObject.Find("RacePrompt");
        raceTimes = GameObject.Find("RaceTimes");
        resetPrompt = GameObject.Find("ResetPrompt");
        resetAction = InputSystem.actions.FindAction("Reset");
        resetAction.Disable();
        resetPrompt.SetActive(false);
        timer.SetActive(false);
        racePrompt.SetActive(false);
        countdown.SetActive(false);
        raceTimes.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (running)
        {
            currentTime += Time.deltaTime;
            
            timerText.text = TimeSpan.FromSeconds(currentTime).ToString(@"mm\:ss\:fff");
        }

        if (resetAction.triggered)
        {
            resetAction.Disable();
            resetPrompt.SetActive(false);
            running = false;
            StartCountdown();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerController.shootAction.Disable();
            racePrompt.SetActive(true);
            racePromptUp = true;
            raceTimes.SetActive(true);
            racePrompt.GetComponent<RacePrompt>().NewTimeTrial(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            racePrompt.SetActive(false);
            racePromptUp = false;
            raceTimes.SetActive(false);
            timer.SetActive(false);
            playerController.shootAction.Enable();
        }
    }

    public void StartCountdown()
    {
        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        countdownActive = true;
        currentTime = 0f;
        racePrompt.SetActive(false);
        countdown.SetActive(true);
        timer.SetActive(true);
        timerText.text = TimeSpan.FromSeconds(currentTime).ToString(@"mm\:ss\:fff");
        player.transform.position = startPoint.position;
        playerController.FreezePlayer();
        playerRB.gravityScale = 0;
        playerRB.linearVelocity = Vector2.zero;
        startCollider.enabled = false;
        raceTimes.SetActive(true);
        timer.SetActive(true);
        yield return new WaitForSeconds(1f);
        StartRace();
    }
    
    private void StartRace()
    {
        resetAction.Enable();
        resetPrompt.SetActive(true);
        playerController.UnFreezePlayer();
        playerRB.gravityScale = 1;
        running = true;
        countdown.SetActive(false);
        countdownActive = false;
    }

    public void StopRace()
    {
        if (running)
        {
            resetAction.Disable();
            resetPrompt.SetActive(false);
            startCollider.enabled = true;
            running = false;
            previousTime = currentTime;
            previousTimeText.text = TimeSpan.FromSeconds(previousTime).ToString(@"mm\:ss\:fff");
            if (currentTime < bestTime || bestTime == 0f)
            {
                bestTime = currentTime;
                bestTimeText.text = TimeSpan.FromSeconds(bestTime).ToString(@"mm\:ss\:fff");
            }
            
            Invoke("ResetTime", 5f);
        }
        
    }

    private void ResetTime()
    {
        
        if (!racePromptUp && !running && !countdownActive)
        {
            timer.SetActive(false);
            raceTimes.SetActive(false);
        }
        
    }
}
