using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sign : BaseInteractableObj
{
    [SerializeField] private GameObject uiElement; 
    [SerializeField] private GameObject _uiSign;
    [SerializeField] private bool _uiSignActive;

    public override void Awake()
    {
        base.Awake();
    }
    void Update()
    {
        if(_uiSignActive == true)
        {
            playerInputHandler.movementInput = Vector2.zero;
        }
    }
    public override void Interacted()
    {
        if (!_uiSignActive)
        {
            // Ativar a UI quando interagir e não estiver ativa
            Debug.Log("Interacted with " + gameObject.name);
            _uiSign.SetActive(true);
            _uiSignActive = true;
            Debug.Log(playerInputHandler.movementInput);
        }
        else
        {
            // Desativar a UI quando interagir e já estiver ativa
            _uiSignActive = false;
            _uiSign.SetActive(false);
        }
        
        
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
}
