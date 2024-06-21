using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    // A cena atual em que o jogador está
   
    public Animator _animator;
    public GameObject uiFadeIn;
    public GameObject uiFadeOut;
    private Scene _currentScene;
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
        if(GetCurrentSceneIndex() != _previousIndex && eventInvoked == true)
        {
            _animator.SetBool("FadeOut",false);
            uiFadeOut.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void LoadSceneByIndex()
    {   
        _previousIndex = GetCurrentSceneIndex();
        int buildIndex = GetCurrentSceneIndex() + 1;
        SceneManager.LoadScene(buildIndex);
        eventInvoked = true;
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
        uiFadeIn.gameObject.SetActive(false);
        FadeOut();
        _currentScene = scene;
        onLevelChangeStoreTime?.Invoke();
        onLevelChange?.Invoke();
    }

    public void FadeIn()
    {
        Debug.Log("Fading In");
        uiFadeIn.gameObject.SetActive(true);
        _animator.SetBool("FadeIn",true);
    }

    public void FadeOut()
    {
        Debug.Log("Fading Out");
        uiFadeOut.gameObject.SetActive(true);
        _animator.SetBool("FadeOut",true);
    }
}
