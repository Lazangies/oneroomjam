using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private PlayerController player;
    private bool isPaused = false;
    private InputAction pauseAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        pauseAction = InputSystem.actions.FindAction("Pause");
    }

    // Update is called once per frame
    void Update()
    {
        if (pauseAction.triggered)
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if(!isPaused)
        {
            isPaused = true;
            Time.timeScale = 0;
            player.FreezePlayer();
        }
        else
        {
            isPaused = false;
            Time.timeScale = 1;
            player.UnFreezePlayer();
        }
    }
    
    
}
