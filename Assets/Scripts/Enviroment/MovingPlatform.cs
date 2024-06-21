using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Transform _startWaypoint;
    [SerializeField] private Transform _endWaypoint;
    [SerializeField] private float _platformMovingSpeed;
    private TimeCycleManager _timeCycleManagerInstance;
    private MovingPlatformTrigger _movingPlatformTrigger;
    private bool _isMoving = false;
    [SerializeField] private Transform _currentTarget;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        transform.position = _startWaypoint.position;
        _timeCycleManagerInstance = TimeCycleManager.instance;
        _movingPlatformTrigger = MovingPlatformTrigger.instance;
        _movingPlatformTrigger.onTriggerActivated.AddListener(MovePlatform);
        if(_timeCycleManagerInstance != null)
        {
            _timeCycleManagerInstance.onReset.AddListener(ResetMovingPlatform);
        }
        else
        {
            Debug.Log("Time cyle not found");
        }
        _currentTarget = _endWaypoint;
    }

    void Update()
    {
        if (_isMoving)
        {
            Debug.Log("Moving");

            float step = _platformMovingSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, _currentTarget.position, step);

            
            if (Vector3.Distance(transform.position, _currentTarget.position) < 0.001f)
            {
                _currentTarget = _currentTarget == _endWaypoint ? _startWaypoint : _endWaypoint;
            }
        }
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            other.gameObject.transform.SetParent(transform);
        }
    }

    public void OnCollisionExit2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            other.gameObject.transform.SetParent(null);
        }
    }
    public void MovePlatform()
    {
        _isMoving = true;
        _audioSource.Play();
        _animator.SetBool("Moving", true);
    }

    public void ResetMovingPlatform()
    {
        transform.position = _startWaypoint.position;
        _audioSource.Stop();
        _currentTarget = _endWaypoint;
        _animator.SetBool("Moving", false);
        _isMoving = false;
    }
}
