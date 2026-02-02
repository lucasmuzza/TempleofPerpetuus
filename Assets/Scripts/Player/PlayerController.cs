using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerInput))] 
public class PlayerController : MonoBehaviour
{
    public static PlayerController instance { get; private set; }

    [Header("Components")]
    [SerializeField] private PlayerInputHandler _playerInputHandler;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private BoxCollider2D _col;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Material _material;
    [SerializeField] private Transform _resetPos;

    [Space(10)]

    [Header("Ground Check")]
    [SerializeField] private bool _isGrounded;
    [SerializeField] private bool _isInAir;
    [SerializeField] private bool _isHanging;
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private Transform _groundCheck; // Novo ponto de verificação no pé
    [SerializeField] private float _groundCheckRadius = 0.2f; // Novo raio do CircleCast
    private float _lastTimeGrounded;
    private float _lastTimeCoyote;

    [Space(10)]

    [Header("Movement")]
    [SerializeField] private float _moveInput;
    [SerializeField] private float _speed = 5f;

    [Space(10)]

    [Header("Jump")]
    [SerializeField] private bool _canJump;
    [SerializeField] private bool _jumpBuffered;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _jumpBuffer = 0.2f;
    [SerializeField] private float _jumpCoyoteTime = 0.3f;
    private bool _audioPlayed; // Variável para controlar o áudio

    [Space(10)]

    [Header("Fall")]
    [SerializeField] private float _fallMultiplier = 2.5f;
    [SerializeField] private float _lowJumpMultiplier = 2f;

    [Space(10)]

    [Header("SFX")]
    [SerializeField] private List<AudioClip> _clips = new List<AudioClip>();

    [Space(10)]

    [Header("VFX")]
    [SerializeField] private bool _isVisible;

    public float revealDuration = 1.0f; // Duration for the reveal effect
    private Vector2 direction;
    private SceneController _sceneControllerInstance;
    private GameManager _gameManagerInstance;
    [SerializeField] private DangerObjs[] _dangerObjs;
    private Transform[] _temps;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        // else
        // {
        //     Destroy(gameObject); 
        // }
    }

    private void Start()
    {
        _playerInputHandler = GetComponent<PlayerInputHandler>();
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<BoxCollider2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _audioSource = GetComponent<AudioSource>();
        _material = GetComponent<Renderer>().material;
        _material.SetFloat("DissolveAmount", 0f);
        _gameManagerInstance = GameManager.instance;
        _gameManagerInstance.onOpenPauseMenu.AddListener(CantJump);
        _gameManagerInstance.onClosePauseMenu.AddListener(CanJump);
        _temps = FindObjectsOfType<Transform>();
        _isVisible = true;

        foreach (Transform temp in _temps)
        {
            if (temp.gameObject.CompareTag("ResetPoint"))
            {
                _resetPos = temp;
                break;
            }
            else
            {
                continue;
            }
        }
        _sceneControllerInstance = SceneController.instance;
        _sceneControllerInstance.onLevelChange.AddListener(Reset);
    }

    private void Update()
    {
        _lastTimeCoyote += Time.deltaTime;

        if (_isHanging && _playerInputHandler.DidJump())
        {
            HandleJumpFromHang();
        }

        if (_isVisible == false)
        {
            transform.position = _resetPos.position;
            transform.rotation = _resetPos.rotation;
            _material.SetFloat("_DissolveAmount", 0f);
            _isVisible = true;
        }

        if (_playerInputHandler.DidJump())
        {
            if ((_isGrounded || _lastTimeCoyote < _jumpCoyoteTime) && !_isHanging)
            {
                _canJump = true;
                HandleJump();
            }
        }
        // if(_moveInput != 0)
        // {
        //     _isMoving = true;
        // }
        // else if(_moveInput != 0 && _isGrounded)
        // {
            
        // }
        // else{
        //     _isMoving = false;
        // }
        // Debug.Log(_isMoving);
    }

    private void FixedUpdate()
    {
        CheckGroundStatus();

        if (_isHanging) return;

        if (_playerInputHandler.DidInteract())
        {
            _animator.SetBool("Interacting", true);
        }

        if (_isGrounded)
        {
            _animator.SetBool("Jumping", false);
            _animator.SetBool("Falling", false);
            _lastTimeGrounded = Time.time;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f); // Reset vertical velocity on ground
            _isInAir = false;
            _canJump = true;
            _lastTimeCoyote = 0f;
            _audioPlayed = false; // Reseta o controle de áudio ao tocar o chão
        }
        else if (!_isGrounded && !_isHanging)
        {
            _isInAir = true;
            _canJump = false;
            _animator.SetBool("Falling", true);

            // Apply gravity modifiers
            if (_rb.linearVelocity.y < 0)
            {
                _rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (_fallMultiplier - 1) * Time.fixedDeltaTime;
            }
            else if (_rb.linearVelocity.y > 0)
            {
                _rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (_lowJumpMultiplier - 1) * Time.fixedDeltaTime;
            }
        }

        if (_playerInputHandler.DidJump() && _canJump)
        {
            if (_isGrounded || (Time.time - _lastTimeGrounded <= _jumpBuffer))
            {
                HandleJump();
            }
            else
            {
                _jumpBuffered = true;
            }
        }

        HandleMovement();
        // if(_moveInput != 0 && _isGrounded)
        // {
        //     _audioSource.clip = _clips[0];
        //     _audioSource.Play();
        // }
        // else if( _moveInput == 0 && _isGrounded)
        // {
        //     _audioSource.Stop();
        // }

        // Handle Jump Buffered
        if (_jumpBuffered && _isGrounded)
        {
            HandleJump();
        }

        // Handle Edge Grabbing
        //Can add the try bool because it doesn't allow to grab when falling multiple times like in the scene 06
        if (_isInAir && !_isGrounded && IsTouchingSide())
        {
            HandleEdgeGrabbing();
        }
    }

    private void CheckGroundStatus()
    {
        _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);
    }

    public void StopInteracting()
    {
        _animator.SetBool("Interacting", false);
    }

    #region Die and Reset
    public void Reset()
    {
        _material.SetFloat("_DissolveAmount", 0f);
        _isVisible = true;
        transform.position = _resetPos.position;
        transform.rotation = _resetPos.rotation;
    }

    public void Die()
    {
        _audioSource.clip = _clips[2];
        _audioSource.Play();
        Debug.Log("Dying");
        _animator.SetBool("Moving", false);
        _animator.SetBool("Falling", false);
        _animator.SetBool("Jumping", false);
        
        if (_isVisible)
        {
            StartCoroutine(Desintegrate());
        }
    }

    private IEnumerator Desintegrate()
    {
        float elapsedTime = 0f;

        while (elapsedTime < revealDuration)
        {
            elapsedTime += Time.deltaTime;
            float revealAmount = Mathf.Lerp(0f, 1.1f, elapsedTime / revealDuration);
            _material.SetFloat("_DissolveAmount", revealAmount);
            yield return null;
        }

        _material.SetFloat("DissolveAmount", 0f);
        _isVisible = false;
    }
    #endregion

    private void HandleMovement()
    {
        _moveInput = _playerInputHandler.movementInput.x;
        if (_moveInput != 0)
        {
            _animator.SetBool("Moving", true);
            if (_moveInput > 0)
            {
                _spriteRenderer.flipX = false;
            }
            else if (_moveInput < 0)
            {
                _spriteRenderer.flipX = true;
            }
        }
        else
        {
            _animator.SetBool("Moving", false);
        }

        _rb.linearVelocity = new Vector2(_moveInput * _speed, _rb.linearVelocity.y);
    }

    private void CantJump()
    {
        _canJump = false;
    }

    private void CanJump()
    {
        _canJump = true;
    }

    private void HandleJump()
    {
        _animator.SetBool("Jumping", true);
        _rb.linearVelocity = Vector2.up * _jumpForce;
        if (!_audioPlayed)
        {
            _audioSource.clip = _clips[1];
            _audioSource.Play();
            _audioPlayed = true; // Define como true após tocar o áudio
        }
        _isInAir = true;
        _canJump = false;
        _isGrounded = false;
        _isHanging = false;
        _jumpBuffered = false;
    }

    private void HandleJumpFromHang()
    {
       
        _audioSource.clip = _clips[1];
        _audioSource.Play();
        _audioPlayed = true; // Define como true após tocar o áudio
        _rb.gravityScale = 1f;
        _rb.linearVelocity = Vector2.up * (_jumpForce + 3.2f);
        _jumpBuffered = false;
        _isHanging = false;
        _isInAir = true;
        _animator.SetBool("Jumping", true);
        _animator.SetBool("Grabing", false);
    }

    private bool IsTouchingSide()
    {
        direction = Vector2.right * Mathf.Sign(_moveInput);
        Vector2 handLevel = (Vector2)_col.bounds.center + Vector2.up * _col.bounds.extents.y;
        RaycastHit2D hit = Physics2D.Raycast(handLevel, direction, _col.bounds.extents.x + 0.1f, _groundLayer);
        return hit.collider != null;
    }

    private void HandleEdgeGrabbing()
    {
        Vector2 headLevel = (Vector2)_col.bounds.center + Vector2.up * _col.bounds.extents.y;
        direction = Vector2.right * Mathf.Sign(_moveInput);
        RaycastHit2D hit = Physics2D.Raycast(headLevel, direction, 1f, _groundLayer);
        Debug.DrawRay(headLevel, direction * 1f, Color.red);
        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent<GrabableLedge>(out GrabableLedge grabableLedge))
            {
                grabableLedge.Grab(hit.point, Mathf.Sign(_moveInput));
                _animator.SetBool("Grabing", true);
                _animator.SetBool("Jumping", false);
                _rb.gravityScale = 0f;
                _rb.linearVelocity = Vector2.zero;
                _isInAir = false;
                _isGrounded = false;
                _isHanging = true;
                _canJump = true;
            }
            else
            {
                _canJump = false;
            }
        }
        else
        {
            _canJump = false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (_groundCheck != null)
        {
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius); // CircleCast visualization at feet
        }

        Vector3 center = _col.bounds.center;
        Vector3 extents = new Vector3(_col.bounds.extents.x + 0.1f, 0f, 0f);

        Vector3 leftPoint = center - extents;
        Vector3 rightPoint = center + extents;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(leftPoint, rightPoint);

        Gizmos.color = Color.green;
        Vector2 handLevel = (Vector2)_col.bounds.center + Vector2.up * _col.bounds.extents.y;
        Gizmos.DrawRay(handLevel, Vector2.right * _col.bounds.extents.x * Mathf.Sign(_moveInput));
    }
}
