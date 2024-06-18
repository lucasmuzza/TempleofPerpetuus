using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BaseInteractableObj : MonoBehaviour, Interactable
{
    public Transform _uiElementTransform;
    public PlayerInputHandler playerInputHandler;
    public bool isInRange;
    protected GameObject uiObj;

    public virtual void Awake()
    {
        playerInputHandler = FindFirstObjectByType<PlayerInputHandler>();
        isInRange = false;
    }
    void Start()
    {
        playerInputHandler = FindFirstObjectByType<PlayerInputHandler>();
        isInRange = false;
    }

    void Update()
    {
        
    }

    public virtual void Interacted()
    {
        Debug.Log("Interacted with " + gameObject.name);
    }

    public virtual void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            playerInputHandler.onInteract.AddListener(Interacted);
            isInRange = true;
        }
    }

    public virtual void OnTriggerExit2D(Collider2D other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Destroy(uiObj);
            playerInputHandler.onInteract.RemoveListener(Interacted);
            isInRange = false;
        }
    }

    
}
