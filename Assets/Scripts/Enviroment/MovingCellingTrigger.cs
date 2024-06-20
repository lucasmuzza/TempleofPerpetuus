using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MovingCellingTrigger : MonoBehaviour
{
    public static MovingCellingTrigger instance;
    [SerializeField] private Collider2D _col;
    public UnityEvent onTriggerActivated;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        else{
            //Destroy(gameObject);
        }
    }
    public void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            onTriggerActivated?.Invoke();
        }   
    }
}
