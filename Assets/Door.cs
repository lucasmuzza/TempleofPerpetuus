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
        levers.Add(lever);
    }

    private void OpenDoor()
    {
        Debug.Log("Open the door");
    }
}
