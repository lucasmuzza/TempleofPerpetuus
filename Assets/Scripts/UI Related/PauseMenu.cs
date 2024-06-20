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
    public GameManager gameManagerInstance;
    public GameObject uiObj;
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
        gameManagerInstance = GameManager.instance;
        gameManagerInstance.onOpenPauseMenu.AddListener(OpenPauseMenu);
        uiObj = GetComponentInChildren<GameObject>();
    }

    void Update()
    {
        
    }
    
    public void OpenPauseMenu()
    {
        uiObj.gameObject.SetActive(true);
    }

    public void ResumeGameplay()
    {
        onResumeButtonClicked?.Invoke();
        uiObj.gameObject.SetActive(false);
    }

    public void MainMenu()
    {
        uiObj.gameObject.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }
}
