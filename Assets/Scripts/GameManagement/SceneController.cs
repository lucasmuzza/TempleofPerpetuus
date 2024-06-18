using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    // A cena atual em que o jogador está
    private Scene _currentScene;
    private Animator _animator;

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
        if(Input.GetKeyDown(KeyCode.E))
        {
            _animator.SetBool("FadeOut",true);
            Debug.Log("Changing scene");
            //LoadSceneByIndex();
        }
    }

    private void OnDestroy()
    {

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void LoadSceneByIndex()
    {   
        
        int buildIndex = GetCurrentSceneIndex() + 1;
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
    }
}
