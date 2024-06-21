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
    public float _currentRecoverAmount; // Current amount of time recovered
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

    private float halfTimePoint;
    private float quarterTimePoint;
    private bool halfTimeReached;
    private bool quarterTimeReached;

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
        FindResetPosition();
        cycleTimer = cycleDuration;
        player = FindFirstObjectByType<PlayerController>().gameObject;
        player.GetComponent<PlayerInputHandler>().onRestartLevel.AddListener(RestartLevel);
        timeIncreaserPlatform = FindFirstObjectByType<TimeIncreaserPlatform>();
        _sceneControllerInstance = SceneController.instance;
        _sceneControllerInstance.onLevelChangeStoreTime.AddListener(StoreCurrentTime);
        _sceneControllerInstance.onLevelChangeStoreTime.AddListener(FindPlayerAndResetPos);
        if (timeIncreaserPlatform != null)
        {
            timeIncreaserPlatform.onIncreamentingTime.AddListener(StartIncrementingTime);
            timeIncreaserPlatform.onStopIncreamentingTime.AddListener(StopIncrementingTime);
        }
        else
        {
            Debug.Log("Couldn't find the TimeIncreaserPlatform");
        }
        Debug.Log(currentRestartLevelAmount);
        isIncrementingTime = false;

        halfTimePoint = cycleDuration / 2f;
        quarterTimePoint = cycleDuration / 4f;
        halfTimeReached = false;
        quarterTimeReached = false;
    }

    void Update()
    {
        if (!isIncrementingTime)
        {
            cycleTimer -= Time.deltaTime;
            if (cycleTimer <= 0)
            {
                ResetCycle();
            }
        }
        else
        {
            if (_currentRecoverAmount < _maxAmountOfRecover)
            {
                float recoverAmount = Time.deltaTime;
                if (_currentRecoverAmount + recoverAmount > _maxAmountOfRecover)
                {
                    recoverAmount = _maxAmountOfRecover - _currentRecoverAmount;
                }
                _currentRecoverAmount += recoverAmount;
                cycleTimer = Mathf.Min(cycleTimer + recoverAmount, cycleDuration);
            }
            else
            {
                isIncrementingTime = false;
                Debug.Log("Reached maximum recoverable amount");
            }
        }

        CheckAndUpdateSprites();
    }

    void CheckAndUpdateSprites()
    {
        if (!halfTimeReached && cycleTimer <= halfTimePoint)
        {
            halfTimeReached = true;
            onUpdateSprites?.Invoke();
        }
        if (!quarterTimeReached && cycleTimer <= quarterTimePoint)
        {
            quarterTimeReached = true;
            onUpdateSprites?.Invoke();
        }
    }

    void ResetCycle()
    {
        cycleTimer = cycleDuration;
        _currentRecoverAmount = 0; // Reset the recover amount
        halfTimeReached = false;
        quarterTimeReached = false;
        SceneController.instance.LoadSceneByName("Level01");
        if (player != null && resetPosition != null)
        {
            player.transform.position = resetPosition.position;
            player.transform.rotation = resetPosition.rotation;
        }
        else if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>().gameObject;
            player.transform.position = resetPosition.position;
            player.transform.rotation = resetPosition.rotation;
        }
    }

    public float GetRemainingTime()
    {
        return cycleTimer;
    }

    void FindPlayerAndResetPos()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>().gameObject;
        }
        FindResetPosition();
    }

    void FindResetPosition()
    {
        Transform[] _temps = FindObjectsOfType<Transform>();
        foreach (Transform temp in _temps)
        {
            if (temp.gameObject.CompareTag("ResetPoint"))
            {
                resetPosition = temp;
                break;
            }
        }
    }

    public void StartIncrementingTime()
    {
        isIncrementingTime = true;
        Debug.Log(isIncrementingTime);
    }

    public void StopIncrementingTime()
    {
        isIncrementingTime = false;
    }

    public void StoreCurrentTime()
    {
        _sceneStartTime = cycleTimer;
        Debug.Log("The scene Start time is: " + _sceneStartTime);
        timeIncreaserPlatform = FindFirstObjectByType<TimeIncreaserPlatform>();
        if (timeIncreaserPlatform != null)
        {
            timeIncreaserPlatform.onIncreamentingTime.AddListener(StartIncrementingTime);
            timeIncreaserPlatform.onStopIncreamentingTime.AddListener(StopIncrementingTime);
        }
    }

    public void RestartLevel()
    {
        if (currentRestartLevelAmount > 0)
        {
            onReset?.Invoke();
            currentRestartLevelAmount -= 1;
            restartLevelAmount = currentRestartLevelAmount;
            cycleTimer = _sceneStartTime;
            player.GetComponent<PlayerController>().Die();
            Debug.Log(currentRestartLevelAmount);
        }
        else
        {
            ResetCycle();
        }
    }
}
