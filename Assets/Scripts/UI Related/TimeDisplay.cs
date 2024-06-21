using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimeDisplay : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    private TimeCycleManager timeCycleManager;

    private void Start()
    {
        timeCycleManager = TimeCycleManager.instance;
    }

    private void Update()
    {
        if (timeCycleManager != null)
        {
            float remainingTime = timeCycleManager.GetRemainingTime();
            int minutes = Mathf.FloorToInt(remainingTime / 60F);
            int seconds = Mathf.FloorToInt(remainingTime % 60F);
            timeText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        }
    }
}
