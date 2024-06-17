using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Levers : BaseInteractableObj 
{
    [SerializeField] private GameObject uiElement; 
    public UnityEvent<GameObject> onLeverActivated;

    public override void Interacted()
    {
        base.Interacted();
        onLeverActivated?.Invoke(gameObject);
    }
    public override void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            playerInputHandler.onInteract.AddListener(Interacted);
            uiObj = Instantiate(uiElement,_uiElementTransform.position,Quaternion.identity);
            isInRange = true;
        }
    }
    public override void OnTriggerExit2D(Collider2D other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Destroy(uiObj);
            playerInputHandler.onInteract.RemoveListener(Interacted);
        }
    }
}
