using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _startWaypoint;
    [SerializeField] private Transform _endWaypoint;
    [SerializeField] private float _platformMovingSpeed;
    private TimeCycleManager _timeCycleManagerInstance;
    private MovingPlatformTrigger _movingPlatformTrigger;
    private bool _isMoving = false;
    private bool _hasReseted = false;
    private Transform _currentTarget;

    void Start()
    {
        _animator = GetComponent<Animator>();
        transform.position = _startWaypoint.position;
        _timeCycleManagerInstance = TimeCycleManager.instance;
        _movingPlatformTrigger = MovingPlatformTrigger.instance;
        _timeCycleManagerInstance.onReset.AddListener(ResetMovingPlatform);
        _movingPlatformTrigger.onTriggerActivated.AddListener(MovePlatform);
        
        _currentTarget = _endWaypoint; // Inicialmente, a plataforma se moverá em direção ao ponto final
    }

    void Update()
    {
        if (_hasReseted == true)
        {
            _timeCycleManagerInstance.onReset.RemoveListener(ResetMovingPlatform);
        }

        if (_isMoving)
        {
            // Mover a plataforma
            float step = _platformMovingSpeed * Time.deltaTime; // Calcular o passo de movimento baseado na velocidade e tempo
            transform.position = Vector3.MoveTowards(transform.position, _currentTarget.position, step);

            // Verificar se a plataforma alcançou o ponto alvo
            if (Vector3.Distance(transform.position, _currentTarget.position) < 0.001f)
            {
                // Alternar entre o ponto inicial e o ponto final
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
    private void MovePlatform()
    {
        _isMoving = true;
        _animator.SetBool("Moving", true);
    }

    private void ResetMovingPlatform()
    {
        transform.position = _startWaypoint.position;
        _currentTarget = _endWaypoint; // Redefinir o alvo para o ponto final
        _hasReseted = true;
        _animator.SetBool("Moving", false);
        _isMoving = false; // Parar a plataforma até que o evento de ativação do gatilho ocorra novamente
    }
}
