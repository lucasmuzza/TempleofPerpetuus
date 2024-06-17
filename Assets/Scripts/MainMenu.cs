using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;   

    public void OnPlay()
    {
        Debug.Log("Starting game");
        _audioSource.Play();
        SceneManager.LoadScene("StartCutscene");
        
    }

    public void OnOptions()
    {

    }

    public void OnQuit()
    {
        _audioSource.Play();
        Application.Quit();
        Debug.Log("Quitting");
    }
}
