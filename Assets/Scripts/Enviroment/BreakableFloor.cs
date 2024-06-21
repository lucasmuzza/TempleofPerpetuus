using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableFloor : MonoBehaviour
{
    [SerializeField] private Material _material;
    [SerializeField] private Collider2D _col;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private bool _isVisible;
    [SerializeField] private float _timeToReveal = 4f;
    [SerializeField] private float _revealDuration = 1.0f; // Duration for the reveal effect
    private bool _canRegenerate;
    private float _time;
    void Start()
    {
        _isVisible = true;
        _material = GetComponent<Renderer>().material;
        _material.SetFloat("DissolveAmount",0f);
        _canRegenerate = false;
        _col = GetComponent<Collider2D>();
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        _time += Time.deltaTime;
        if(_canRegenerate && _time >= _timeToReveal)
        {
            StartCoroutine(Reapear());
        }
    }
    public void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            if(_isVisible)
            {
                StartCoroutine(Desintegrate());
                _canRegenerate = true;
                _time = 0f;
            }  
        }
    }
    private IEnumerator Desintegrate()
    {
        float elapsedTime = 0f;
        _audioSource.Play();   
        while (elapsedTime < _revealDuration)
        {
            elapsedTime += Time.deltaTime;
            float revealAmount = Mathf.Lerp( 0f,1.1f, elapsedTime / _revealDuration);
            _material.SetFloat("_DissolveAmount", revealAmount);
            yield return null;
        }

        // Garantir que a plataforma esteja totalmente visível no final
        _col.enabled = false;
        _material.SetFloat("DissolveAmount", 1.1f);
        _isVisible = false;
    }
    private IEnumerator Reapear()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < _revealDuration)
        {
            elapsedTime += Time.deltaTime;
            float revealAmount = Mathf.Lerp( 1.1f,0f, elapsedTime / _revealDuration);
            _material.SetFloat("_DissolveAmount", revealAmount);
            
            yield return null;
        }

        // Garantir que a plataforma esteja totalmente visível no final
        _col.enabled = true;
        _material.SetFloat("DissolveAmount", 0f);
        _isVisible = true;
    }
}
