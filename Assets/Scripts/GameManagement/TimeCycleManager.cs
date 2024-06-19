using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class TimeCycleManager : MonoBehaviour
{
    public static TimeCycleManager instance { get; private set; }

    public static int restartLevelAmount;
    public float cycleDuration; // Time in seconds for each cycle
    public float _maxAmountOfRecover;
    public int currentRestartLevelAmount;
    public Transform resetPosition;
    public GameObject player;
    public TimeIncreaserPlatform timeIncreaserPlatform;

    public UnityEvent onReset;
    public UnityEvent onUpdateSprites;

    private float cycleTimer;
    private bool isIncrementingTime;
    private SceneController _sceneControllerInstance;
    private float _sceneStartTime;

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
        currentRestartLevelAmount = 3;
        restartLevelAmount = currentRestartLevelAmount;
    }

    void Start()
    {
        Transform[] _temps = FindObjectsOfType<Transform>();
        foreach(Transform temp in _temps)
        {
            if(temp.gameObject.CompareTag("ResetPoint"))
            {
                resetPosition = temp;
                break;
            }
            else{
                continue;
            }
        }
        cycleTimer = cycleDuration;
        player = FindFirstObjectByType<PlayerController>().gameObject;
        player.GetComponent<PlayerInputHandler>().onRestartLevel.AddListener(RestartLevel);
        timeIncreaserPlatform = FindFirstObjectByType<TimeIncreaserPlatform>();
        _sceneControllerInstance = SceneController.instance;
        _sceneControllerInstance.onLevelChangeStoreTime.AddListener(StoreCurrentTime);
        _sceneControllerInstance.onLevelChangeStoreTime.AddListener(FindPlayerAndResetPos);
        if(timeIncreaserPlatform == null)
        {
            Debug.Log("Couldn't find the TimeIncreaserPlatform");
        }
        if(timeIncreaserPlatform != null)
        {
            timeIncreaserPlatform.onIncreamentingTime.AddListener(StartIncrementingTime);
            timeIncreaserPlatform.onStopIncreamentingTime.AddListener(StopIncrementingTime);
        }
        Debug.Log(currentRestartLevelAmount);
    }

    void Update()
    {
        Debug.Log(cycleTimer);
        if(timeIncreaserPlatform != null)
        {
            if (!isIncrementingTime)
            {
                // Decrement the timer each frame
                cycleTimer -= Time.deltaTime;

                // Check if the cycle time has ended
                if (cycleTimer <= 0)
                {
                    ResetCycle();
                }
            }
            else
            {
                // Increment the timer each frame
                cycleTimer += Time.deltaTime;

                // Check if the cycle timer exceeds the maximum recoverable amount
                if (cycleTimer > _sceneStartTime + _maxAmountOfRecover)
                {
                    cycleTimer = _sceneStartTime + _maxAmountOfRecover; // Prevent exceeding the max recoverable amount
                }

                // Ensure cycle timer does not exceed the total cycle duration
                if (cycleTimer > cycleDuration)
                {
                    cycleTimer = cycleDuration; // Prevent exceeding the max cycle duration
                }
            }
        }
    }

    void ResetCycle()
    {
        // Reset the cycle timer
        cycleTimer = cycleDuration;
        SceneController.instance.LoadSceneByName("TempleStart");
        // Teleport the player to the initial position
        if (player != null && resetPosition != null)
        {
            player.transform.position = resetPosition.position;
            player.transform.rotation = resetPosition.rotation;
        }
        else if(player == null)
        {
            player = FindFirstObjectByType<PlayerController>().gameObject;
            player.transform.position = resetPosition.position;
            player.transform.rotation = resetPosition.rotation;
        }
    }

    void FindPlayerAndResetPos()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>().gameObject;
        }
        Transform[] _temps = FindObjectsOfType<Transform>();
        foreach(Transform temp in _temps)
        {
            if(temp.gameObject.CompareTag("ResetPoint"))
            {
                resetPosition = temp;
                break;
            }
            else{
                continue;
            }
        }
    }

    public void StartIncrementingTime()
    {
        isIncrementingTime = true;
    }

    public void StopIncrementingTime()
    {
        isIncrementingTime = false;
    }

    public void StoreCurrentTime()
    {
        _sceneStartTime = cycleTimer;
        Debug.Log("The scene Start time is: " + _sceneStartTime);
    }

    public void RestartLevel()
    {
        if(currentRestartLevelAmount > 0)
        {
            onReset?.Invoke();
            currentRestartLevelAmount -= 1;
            restartLevelAmount = currentRestartLevelAmount;
            cycleTimer = _sceneStartTime;
            player.GetComponent<PlayerController>().Die();
            Debug.Log(currentRestartLevelAmount);
            }
            else{
                ResetCycle();
            }
    }
        
}
