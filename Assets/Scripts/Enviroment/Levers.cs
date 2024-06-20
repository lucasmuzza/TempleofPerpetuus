using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Levers : BaseInteractableObj 
{
    [SerializeField] private GameObject uiElement; 
    [SerializeField] private Animator _animator;
    [SerializeField] private MovingCellingTrigger _movingCellingTrigger;
    [SerializeField] private MovingPlatformTrigger _movingPlatformTrigger;
    public UnityEvent<GameObject> onLeverActivated;

    public override void Awake()
    {
        base.Awake();
        _animator = GetComponentInChildren<Animator>();   
    }
    public void Start()
    {
        _movingCellingTrigger = GetComponent<MovingCellingTrigger>();
        _movingPlatformTrigger = GetComponent<MovingPlatformTrigger>();
        if(_movingCellingTrigger != null)
        {
            _movingCellingTrigger = MovingCellingTrigger.instance;
        }
        else{
            Debug.Log("Dont have the trigger in lever");
        }
        if(_movingPlatformTrigger != null)
        {
            _movingPlatformTrigger = MovingPlatformTrigger.instance;
        }
        else{
            Debug.Log("Dont have the moving platform trigger");
        }
    }
    public override void Interacted()
    {
        base.Interacted();
        
        if(_movingCellingTrigger != null)
        {
            _movingCellingTrigger.onTriggerActivated?.Invoke();
        }
        else if(_movingPlatformTrigger != null)
        {
            _movingPlatformTrigger.onTriggerActivated?.Invoke();
        }
        else{
            onLeverActivated?.Invoke(gameObject);
        }
        _animator.SetTrigger("LeverActive");
    }
    public void ResetLever()
    {
        _animator.SetTrigger("LeverActive");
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
