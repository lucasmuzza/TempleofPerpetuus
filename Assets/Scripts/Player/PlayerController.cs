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
    [Header("Components")]
    [SerializeField] private PlayerInputHandler _playerInputHandler;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private BoxCollider2D _col;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [Space(10)]

    [Header("Ground Check")]
    [SerializeField] private bool _isGrounded;
    [SerializeField] private bool _isInAir;
    [SerializeField] private bool _isHanging;
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private float _groundCheckDistance = 0.1f;
    [SerializeField] private float _lastTimeGrounded;

    [Space(10)]

    [Header("Movement")]
    [SerializeField] private float _moveInput;
    [SerializeField] private float _speed = 5f;

    [Space(10)]

    [Header("Jump")]
    [SerializeField] private bool _jumpBuffered;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _jumpBuffer = 0.2f;

    [Space(10)]

    [Header("Fall")]
    [SerializeField] private float _fallMultiplier = 2.5f;
    [SerializeField] private float _lowJumpMultiplier = 2f;
    private Vector2 direction;

    // Adicione uma variável para rastrear tentativas de agarrar a borda
    private bool _triedToGrabEdge = false;

    private void Start()
    {
        _playerInputHandler = GetComponent<PlayerInputHandler>();
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<BoxCollider2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Handle jump input for hanging state
        if (_isHanging && _playerInputHandler.DidJump())
        {
            HandleJumpFromHang();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * _groundCheckDistance);

        Vector3 center = _col.bounds.center;
        Vector3 extents = new Vector3(_col.bounds.extents.x + 0.1f, 0f, 0f);

        Vector3 leftPoint = center - extents;
        Vector3 rightPoint = center + extents;

        // Draw the horizontal line
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(leftPoint, rightPoint);

        // Draw edge grabbing raycast
        Gizmos.color = Color.green;
        Vector2 handLevel = (Vector2)_col.bounds.center + Vector2.up * _col.bounds.extents.y;
        Gizmos.DrawRay(handLevel, Vector2.right * _col.bounds.extents.x * Mathf.Sign(_moveInput));
    }

    private void FixedUpdate()
    {
        if (_isHanging) return;

        HandleMovement();

        if (_isGrounded)
        {
            _animator.SetBool("Jumping", false);
            _lastTimeGrounded = Time.time;
            _rb.velocity = new Vector2(_rb.velocity.x, 0f);  // Reset vertical velocity on ground
            _isInAir = false;
            _triedToGrabEdge = false; // Reset edge grab attempt when grounded
        }
        else if (!_isGrounded && !_isHanging)
        {
            _isInAir = true;
            // Apply gravity modifiers
            if (_rb.velocity.y < 0)
            {
                _rb.velocity += Vector2.up * Physics2D.gravity.y * (_fallMultiplier - 1) * Time.fixedDeltaTime;
            }
            else if (_rb.velocity.y > 0)
            {
                _rb.velocity += Vector2.up * Physics2D.gravity.y * (_lowJumpMultiplier - 1) * Time.fixedDeltaTime;
            }
        }

        // Jump buffering logic
        if (_playerInputHandler.DidJump())
        {
            if (_isGrounded || (Time.time - _lastTimeGrounded <= _jumpBuffer))
            {
                Debug.Log("Jumping");
                HandleJump();
            }
            else
            {
                _jumpBuffered = true;
            }
        }

        // Handle jump buffered
        if (_jumpBuffered && _isGrounded)
        {
            HandleJump();
        }

        // Update grounded status
        bool groundChecker = Physics2D.Raycast(transform.position, Vector2.down, _groundCheckDistance, _groundLayer);
        _isGrounded = groundChecker;

        // Handle edge grabbing
        if (_isInAir && !groundChecker && !_triedToGrabEdge && IsTouchingSide())
        {
            HandleEdgeGrabbing();
        }
    }

    #region Movement
    private void HandleMovement()
    {
        _moveInput = _playerInputHandler.movementInput.x;
        _rb.velocity = new Vector2(_moveInput * _speed, _rb.velocity.y);

        if (_playerInputHandler.movementInput.x > 0)
        {
            _spriteRenderer.flipX = false;
        }
        else if (_playerInputHandler.movementInput.x < 0)
        {
            _spriteRenderer.flipX = true;
        }

        if (_moveInput != 0)
        {
            _animator.SetBool("Moving", true);
        }
        else
        {
            _animator.SetBool("Idle", true);
            _animator.SetBool("Moving", false);
        }
    }
    #endregion

    #region Jump and Hang Methods
    private void HandleJump()
    {
        Debug.Log("DidJump");
        _animator.SetBool("Jumping", true);
        _rb.velocity = Vector2.up * _jumpForce;
        _isInAir = true;
        _isGrounded = false;
        _isHanging = false;
        _jumpBuffered = false;
    }

    private void HandleJumpFromHang()
    {
        Debug.Log("Jumping from hang");

        _rb.gravityScale = 1f;
        _rb.velocity = Vector2.up * (_jumpForce + 2.5f);
        _jumpBuffered = false;
        _isHanging = false;
        _isInAir = true;
        _animator.SetBool("Jumping", true);
        _animator.SetBool("Grabing", false);
    }

    private bool IsTouchingSide()
    {
        // Use the current move input to determine direction
        direction = Vector2.right * Mathf.Sign(_moveInput);

        // Origin point for the raycast (hand level)
        Vector2 handLevel = (Vector2)_col.bounds.center + Vector2.up * _col.bounds.extents.y;

        // Raycast to detect collision with ground layer
        RaycastHit2D hit = Physics2D.Raycast(handLevel, direction, _col.bounds.extents.x + 0.1f, _groundLayer);

        return hit.collider != null;
    }

    private void HandleEdgeGrabbing()
    {
        // Calculate the direction based on current move input
        direction = Vector2.right * Mathf.Sign(_moveInput);

        // Origin point for the raycast (hand level)
        Vector2 handLevel = (Vector2)_col.bounds.center + Vector2.up * _col.bounds.extents.y;

        // Raycast to detect edge grab
        RaycastHit2D hit = Physics2D.Raycast(handLevel, direction, _col.bounds.extents.x + 0.1f, _groundLayer);

        if (hit.collider != null)
        {
            _animator.SetBool("Grabing", true);
            _animator.SetBool("Jumping", false);

            // Adjust position to snap to the edge
            Vector3 snapPosition = hit.point;
            snapPosition.x -= _col.bounds.extents.x * Mathf.Sign(_moveInput);
            snapPosition.y += _col.bounds.extents.y;
            transform.position = snapPosition - new Vector3(0, 1f, 0); // Adjust as necessary

            // Stop all velocity and disable gravity
            _rb.gravityScale = 0f;
            _rb.velocity = Vector2.zero;

            _isInAir = false;
            _isGrounded = false;
            _isHanging = true;
            Debug.Log("Grabbed Edge");
        }
        else
        {
            _triedToGrabEdge = true; // Mark that an attempt was made
        }
    }
    #endregion
}
