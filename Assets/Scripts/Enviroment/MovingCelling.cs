using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingCelling : MonoBehaviour
{
    [SerializeField] private Transform _startWaypoint;
    [SerializeField] private Transform _endWaypoint;
    [SerializeField] private float _cellingMoveSpeed;
    private TimeCycleManager _timeCycleManagerInstance;
    private MovingCellingTrigger _movingCellingTriggerInstance;
    private bool _isMoving = false;
    private bool _hasReseted = false;
    void Start()
    {
        transform.position = _startWaypoint.position;
        _timeCycleManagerInstance = TimeCycleManager.instance;
        _movingCellingTriggerInstance = MovingCellingTrigger.instance;
        _timeCycleManagerInstance.onTimeRunOut.AddListener(ResetCellingPosition);
        _movingCellingTriggerInstance.onTriggerActivated.AddListener(MoveCelling);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(_hasReseted == true)
        {
            _timeCycleManagerInstance.onTimeRunOut.RemoveListener(ResetCellingPosition);
        }
        if (_isMoving)
        {
            // Mover o teto
            float step = _cellingMoveSpeed * Time.deltaTime; // Calcular o passo de movimento baseado na velocidade e tempo
            transform.position = Vector3.MoveTowards(transform.position, _endWaypoint.position, step);

            // Verificar se o teto alcançou o ponto final
            if (Vector3.Distance(transform.position, _endWaypoint.position) < 0.001f)
            {
                _isMoving = false; // Parar o movimento quando o teto alcançar o ponto final
            }
        }

        if (_hasReseted)
        {
            _timeCycleManagerInstance.onTimeRunOut.RemoveListener(ResetCellingPosition);
        }
    }
    private void MoveCelling()
    {
        _isMoving = true;
    }

    private void ResetCellingPosition()
    {
        transform.position = _startWaypoint.position;
        _hasReseted = true;
    }
}
