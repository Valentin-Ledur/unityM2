using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class PlayerManager : MonoBehaviour
{
    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");

    [Header("Déplacement")]
    [SerializeField] float _moveSpeed = 5f;
    [SerializeField] float _jumpForce = 6f;
    [SerializeField] float _rotationSpeed = 15f;

    [Header("Détection du sol")]
    [SerializeField] Transform _groundCheck;
    [SerializeField] float _groundCheckOffsetY = 0.05f;
    [SerializeField] float _groundCheckRadius = 0.28f;
    [SerializeField] LayerMask _groundLayer = ~0;
    [SerializeField] float _coyoteTime = 0.12f;

    [Header("Chute hors du parcours")]
    [SerializeField] Transform _spawnPoint;
    [SerializeField] float _fallLimitY = 0f;

    [Header("Recul (Obstacles)")]
    [SerializeField] float _knockbackDecay = 12f;
    Vector3 _knockbackVelocity;

    InputAction _moveAction;
    InputAction _jumpAction;
    Rigidbody _rigidbody;
    Vector2 _moveInput;
    Vector3 _moveDir;
    Transform _cameraTransform;
    Animator _paladinController;

    bool _isGrounded;
    float _coyoteTimer;
    float _jumpCooldownTimer;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _paladinController = GetComponent<Animator>();

        _moveAction = InputSystem.actions.FindAction("move");
        _jumpAction = InputSystem.actions.FindAction("jump");
    }

    void OnEnable()
    {
        if (_moveAction != null)
        {
            _moveAction.performed += OnMove;
            _moveAction.canceled += OnMoveCanceled;
            _moveAction.Enable();
        }

        if (_jumpAction != null)
        {
            _jumpAction.performed += OnJump;
            _jumpAction.Enable();
        }
    }

    void OnDisable()
    {
        if (_moveAction != null)
        {
            _moveAction.performed -= OnMove;
            _moveAction.canceled -= OnMoveCanceled;
            _moveAction.Disable();
        }

        if (_jumpAction != null)
        {
            _jumpAction.performed -= OnJump;
            _jumpAction.Disable();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;

        if (Camera.main != null) _cameraTransform = Camera.main.transform;
    }

    void OnMove(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    void OnMoveCanceled(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    void OnJump(InputAction.CallbackContext ctx) => Jump();

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            _moveDir = Vector3.zero;
            return;
        }

        if (transform.position.y < _fallLimitY && _spawnPoint != null)
        {
            TeleportTo(_spawnPoint);
            return;
        }

        UpdateGroundCheck();

        if (_cameraTransform == null)
            return;

        // Tourne le paladin en fonction de la caméra
        float targetYaw = _cameraTransform.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);

        // Calculer la direction de deplacement
        Vector3 camForward = _cameraTransform.forward;
        Vector3 camRight = _cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        _moveDir = camForward * _moveInput.y + camRight * _moveInput.x;

        if (_moveDir.sqrMagnitude > 1f) _moveDir.Normalize();

        _rigidbody.linearVelocity = new Vector3(_moveDir.x * _moveSpeed, _rigidbody.linearVelocity.y, _moveDir.z * _moveSpeed);

        bool isMoving = _moveInput.sqrMagnitude > 0.01f;
        _paladinController.SetBool(IsWalkingHash, isMoving);

    }

    void UpdateGroundCheck()
    {
        if (_jumpCooldownTimer > 0f)
            _jumpCooldownTimer -= Time.deltaTime;

        Vector3 checkPos = GetGroundCheckPosition();
        _isGrounded = Physics.CheckSphere(checkPos, _groundCheckRadius, _groundLayer, QueryTriggerInteraction.Ignore);

        if (_isGrounded && _jumpCooldownTimer <= 0f)
            _coyoteTimer = _coyoteTime;
        else
            _coyoteTimer -= Time.deltaTime;
    }

    void Jump()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (_coyoteTimer <= 0f || _jumpCooldownTimer > 0f)
            return;

        _rigidbody.linearVelocity = new Vector3(_rigidbody.linearVelocity.x, _jumpForce, _rigidbody.linearVelocity.z);
        _coyoteTimer = 0f;
        _jumpCooldownTimer = 0.15f;
    }

    Vector3 GetGroundCheckPosition()
    {
        if (_groundCheck != null)
            return _groundCheck.position;

        return transform.position + Vector3.up * _groundCheckOffsetY;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(GetGroundCheckPosition(), _groundCheckRadius);
    }

    public void TeleportTo(Transform dest)
    {
        if (dest == null) return;

        Vector3 positionDelta = dest.position - transform.position;

        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _moveDir = Vector3.zero;
        _knockbackVelocity = Vector3.zero;

        _rigidbody.position = dest.position;
        _rigidbody.rotation = dest.rotation;
        transform.SetPositionAndRotation(dest.position, dest.rotation);

        CinemachineCore.OnTargetObjectWarped(transform, positionDelta);
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        _rigidbody.linearVelocity = new Vector3(
            _moveDir.x * _moveSpeed + _knockbackVelocity.x,
            _rigidbody.linearVelocity.y,
            _moveDir.z * _moveSpeed + _knockbackVelocity.z
        );

        _knockbackVelocity = Vector3.MoveTowards(_knockbackVelocity, Vector3.zero, _knockbackDecay * Time.fixedDeltaTime);
    }

    public void ApplyKnockback(Vector3 force, float upwardBoost = 2.5f)
    {
        _knockbackVelocity = new Vector3(force.x, 0f, force.z);
        _rigidbody.linearVelocity = new Vector3(
            _rigidbody.linearVelocity.x,
            Mathf.Max(_rigidbody.linearVelocity.y, upwardBoost),
            _rigidbody.linearVelocity.z
        );
    }
}
