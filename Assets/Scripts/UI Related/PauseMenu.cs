using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu instance;

    public UnityEvent onResumeButtonClicked;
    public GameObject pauseMenuUI;
    public bool isPaused = false;
    public GameManager gameManagerInstance;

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
            return;
        }
    }

    private void Start()
    {
        gameManagerInstance = GameManager.instance;
        gameManagerInstance.onOpenPauseMenu.AddListener(OpenPauseMenu);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void OpenPauseMenu()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Pausar o tempo do jogo
        isPaused = true;
    }

    public void Resume()
    {
        Debug.Log("Resume button clicked");
        onResumeButtonClicked?.Invoke();
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // Retomar o tempo do jogo
        isPaused = false;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Pausar o tempo do jogo
        isPaused = true;
    }

    public void LoadMainMenu()
    {
        Debug.Log("MainMenu button clicked");
        Time.timeScale = 1f; // Certificar de que o tempo está correndo ao carregar o menu principal
        SceneManager.LoadScene("MainMenu");
    }
}
