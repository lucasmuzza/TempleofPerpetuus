using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Door : MonoBehaviour
{
    
    public Levers[] leversOnScene;
    public List<GameObject> levers; 
    [SerializeField] private Animator _animator;
    [SerializeField] private bool _hasLevers;
    [SerializeField] private bool _hasOpenedDoor;
    [SerializeField] private DoorTrigger _doorTrigger;
    private SceneController _sceneControllerInstance;
    private TimeCycleManager _timeCycleManagerInstance;
    void Start()
    {
        leversOnScene = FindObjectsOfType<Levers>();
        _animator = GetComponentInChildren<Animator>();
        if(_hasLevers)
        {
            foreach(Levers lever in leversOnScene)
            {
                lever.GetComponent<Levers>().onLeverActivated.AddListener(OnLeverActivated);
            }
        }
        _hasOpenedDoor = false;
        _sceneControllerInstance = SceneController.instance;
        _timeCycleManagerInstance = TimeCycleManager.instance;
        if(_timeCycleManagerInstance != null)
        {
            _timeCycleManagerInstance.onReset.AddListener(CloseDoor);
        }
        else
        {
            Debug.Log("Time cyle not found");
        }
        if(_sceneControllerInstance != null)
        {
            _sceneControllerInstance.onLevelChange.AddListener(ChangeScene);
        }
    }

    void Update()
    {
        if( _hasLevers && levers.Count == leversOnScene.Length)
        {
            OpenDoor();
        }
        else if(!_hasLevers && _doorTrigger.hasPassedIt == true)
        {
            OpenDoor();
        }
    }

    private void OnLeverActivated(GameObject lever)
    {
        if(!levers.Contains(lever))
        {
            levers.Add(lever);
        }
        else
        {
            Debug.Log("Cant add this anymore");
        }
    }

    private void CloseDoor()
    {
        _animator.SetBool("Opening", false);
        _hasOpenedDoor = false;
        _doorTrigger.hasPassedIt = false;
    }
    private void OpenDoor()
    {
        Debug.Log("Open the door");
        _animator.SetBool("Opening", true);
        _hasOpenedDoor = true;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player") && _hasOpenedDoor)
        {
            _sceneControllerInstance.FadeIn();
            _sceneControllerInstance.LoadSceneByIndex();
        }
        
    }
    public void ChangeScene()
    {
       
    }
}
