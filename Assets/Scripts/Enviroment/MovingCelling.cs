using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingCelling : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Transform _startWaypoint;
    [SerializeField] private Transform _endWaypoint;
    [SerializeField] private float _cellingMoveSpeed;
    private TimeCycleManager _timeCycleManagerInstance;
    private MovingCellingTrigger _movingCellingTriggerInstance;
    private bool _isMoving = false;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        transform.position = _startWaypoint.position;
        _timeCycleManagerInstance = TimeCycleManager.instance;
        _movingCellingTriggerInstance = MovingCellingTrigger.instance;
        
        if(_timeCycleManagerInstance != null)
        {
            _timeCycleManagerInstance.onReset.AddListener(ResetCellingPosition);
        }
        else
        {
            Debug.Log("Time cyle not found");
        }
        _movingCellingTriggerInstance.onTriggerActivated.AddListener(MoveCelling);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_isMoving)
        {
            // Mover o teto
            float step = _cellingMoveSpeed * Time.deltaTime; // Calcular o passo de movimento baseado na velocidade e tempo
            transform.position = Vector3.MoveTowards(transform.position, _endWaypoint.position, step);

            // Verificar se o teto alcançou o ponto final
            if (Vector3.Distance(transform.position, _endWaypoint.position) < 0.001f)
            {
                _isMoving = false; // Parar o movimento quando o teto alcançar o ponto final
                _audioSource.Stop();
            }
        }
    }
    public void MoveCelling()
    {
        _isMoving = true;
        _audioSource.Play();
    }

    public void ResetCellingPosition()
    {
        transform.position = _startWaypoint.position;
        _isMoving = false;
        _audioSource.Stop();
    }
}
