using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TimeCycleManager : MonoBehaviour
{
    public static TimeCycleManager instance { get; private set; }

    public float cycleDuration; // Time in seconds for each cycle
    public Transform resetPosition;
    public GameObject player;
    public TimeIncreaserPlatform timeIncreaserPlatform;

    public UnityEvent onTimeRunOut;

    private float cycleTimer;
    private bool isIncrementingTime = false;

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
        cycleTimer = cycleDuration;
        player = FindFirstObjectByType<PlayerController>().gameObject;
        timeIncreaserPlatform = FindFirstObjectByType<TimeIncreaserPlatform>();
        if(timeIncreaserPlatform == null)
        {
            Debug.Log("Couldn't find the TimeIncreaserPlatform");
        }
        if(timeIncreaserPlatform != null)
        {
            timeIncreaserPlatform.onIncreamentingTime.AddListener(StartIncrementingTime);
            timeIncreaserPlatform.onStopIncreamentingTime.AddListener(StopIncrementingTime);
        }
    }

    void Update()
    {
        //Debug.Log(cycleTimer);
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

    public void StartIncrementingTime()
    {
        isIncrementingTime = true;
    }

    public void StopIncrementingTime()
    {
        isIncrementingTime = false;
    }
}
