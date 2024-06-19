using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DangerObjs : MonoBehaviour
{
    [SerializeField] private Collider2D _col;
    public UnityEvent onKillPlayer;
    void Start()
    {
        _col = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter2D(Collision2D other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            onKillPlayer?.Invoke();
            Debug.Log("Killing");
            other.gameObject.GetComponent<PlayerInputHandler>().movementInput = Vector2.zero;
        }
    }
}
