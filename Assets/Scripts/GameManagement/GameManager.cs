using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set;}
    
    public AudioSource audioSource;
    public PlayerController playerControllerInstance;
    public PauseMenu pauseMenuInstance;
    public bool isGamePaused = false;
    public UnityEvent onOpenPauseMenu;
    public UnityEvent onClosePauseMenu;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); 
        }
    }
    void Start()
    {
        isGamePaused = false;
        audioSource = GetComponent<AudioSource>();
        playerControllerInstance = PlayerController.instance;
        pauseMenuInstance = PauseMenu.instance;
        playerControllerInstance.GetComponent<PlayerInputHandler>().onPause.AddListener(OnPause);
        pauseMenuInstance.GetComponent<PauseMenu>().onResumeButtonClicked.AddListener(OnResumeGameplay);
    }

    void Update()
    {
        if(isGamePaused == true)
        {
            playerControllerInstance.GetComponent<PlayerInputHandler>().movementInput = Vector2.zero;
        }
    }

    public void OnPause()
    {
        isGamePaused = true;
        onOpenPauseMenu?.Invoke();
    }
    
    public void OnResumeGameplay()
    {
        isGamePaused = false;
        onClosePauseMenu?.Invoke();
    }
}
