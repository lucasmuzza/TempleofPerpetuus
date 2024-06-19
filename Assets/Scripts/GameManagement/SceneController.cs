using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    // A cena atual em que o jogador está
    private Scene _currentScene;
    private Animator _animator;
    private int _previousIndex;
    private bool eventInvoked = false;
    public UnityEvent onLevelChangeStoreTime;
    public UnityEvent onLevelChange;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance.gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
        _animator = GetComponent<Animator>();
    }
    private void Start()
    {
        
    }
    void Update()
    {
        if(GetCurrentSceneIndex() != _previousIndex && eventInvoked == false)
        {
            onLevelChangeStoreTime?.Invoke();
            onLevelChange?.Invoke();
            eventInvoked = true;
        }
    }

    private void OnDestroy()
    {

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void LoadSceneByIndex()
    {   
        
        int buildIndex = GetCurrentSceneIndex() + 1; // you need to comeback and change to 1 later.
        eventInvoked = false;
        SceneManager.LoadScene(buildIndex);
        
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        Debug.Log(sceneName);
    }

    public int GetCurrentSceneIndex()
    {
        return _currentScene.buildIndex;
    }

    public string GetCurrentSceneName()
    {
        return _currentScene.name;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _currentScene = scene;
        _animator.SetBool("FadeOut",false);
        onLevelChangeStoreTime?.Invoke();
        onLevelChange?.Invoke();
    }
}
