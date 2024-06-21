using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gem : BaseInteractableObj
{
    [SerializeField] private Animator _animator;
    [SerializeField] private GameObject uiElement; 
    [SerializeField] private GameObject uiCanvas;
    public override void Awake()
    {
        base.Awake();
        _animator = GetComponent<Animator>();   
    }
    public override void Interacted()
    {
        base.Interacted();
        uiCanvas.gameObject.SetActive(true);
        _animator.SetBool("FadeIn",true);
        StartCoroutine(WaitForChangeScene());
    }

    public IEnumerator WaitForChangeScene()
    {
        
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("MainMenu");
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
