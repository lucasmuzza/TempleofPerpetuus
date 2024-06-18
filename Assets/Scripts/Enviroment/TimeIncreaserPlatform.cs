using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;

public class TimeIncreaserPlatform : BaseInteractableObj
{
    [SerializeField] private ParticleSystem _particleSystem;
    [SerializeField] private Light2D _light2D;

    
    public UnityEvent onIncreamentingTime;
    public UnityEvent onStopIncreamentingTime;
    
    public override void Awake() 
    {
        base.Awake();
        _particleSystem = GetComponentInChildren<ParticleSystem>();
        _light2D = GetComponentInChildren<Light2D>();
        _light2D.enabled = false;
    }
    public override void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            playerInputHandler.onInteract.AddListener(Interacted);
            _particleSystem.Play();
            onIncreamentingTime?.Invoke();
            isInRange = true;
            _light2D.enabled = true;
        }

    }
    public override void OnTriggerExit2D(Collider2D other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Destroy(uiObj);
            playerInputHandler.onInteract.RemoveListener(Interacted);
            _particleSystem.Stop();
            onStopIncreamentingTime?.Invoke();
            isInRange = false;
            _light2D.enabled = false;
        }
    }
}
