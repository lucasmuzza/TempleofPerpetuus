using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Door : MonoBehaviour
{
    
    public Levers[] leversOnScene;
    public List<GameObject> levers;
    void Start()
    {
        leversOnScene = FindObjectsOfType<Levers>();
        foreach(Levers lever in leversOnScene)
        {
            lever.GetComponent<Levers>().onLeverActivated.AddListener(OnLeverActivated);
        }

    }

    void Update()
    {
        if(levers.Count == leversOnScene.Length)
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

    private void OpenDoor()
    {
        Debug.Log("Open the door");
    }
}
