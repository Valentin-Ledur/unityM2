using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class NewMonoBehaviourScript : MonoBehaviour
{
    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");
    InputAction _moveAction;
    InputAction _jumpAction;
    Rigidbody _rigidbody;
    Vector2 _moveInput;
    float _moveSpeed = 5f;

    Animator _paladinController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("move");
        _moveAction.performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
        _moveAction.canceled += ctx => _moveInput = Vector2.zero;

        _jumpAction = InputSystem.actions.FindAction("jump");
        _jumpAction.performed += ctx => Jump();

        _rigidbody = GetComponent<Rigidbody>();
        _paladinController = GetComponent<Animator>();

        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;

        // attribuer une vitesse
        // _rigidbody.linearVelocity
    }

    void OnEnable()
    {
        _moveAction?.Enable();
        _jumpAction?.Enable();
    }

    void OnDisable()
    {
        _moveAction?.Disable();
        _jumpAction?.Disable();
    }

    // Update is called once per frame
    void Update()
    {

        if (_moveAction != null)
        {
            Vector3 move = new(_moveInput.x, 0, _moveInput.y);
            // this.transform.Translate(move * _moveSpeed * Time.deltaTime);
            _rigidbody.linearVelocity = new(move.x * _moveSpeed, _rigidbody.linearVelocity.y, move.z * _moveSpeed);
            //_rigidbody.inertiaTensor = new(67, 67, 67);
            //_rigidbody.AddForce(0,2,0);

            bool isMoving = _moveInput.sqrMagnitude > 0.01f;
            _paladinController.SetBool(IsWalkingHash, isMoving);
        }

        if (_jumpAction != null && _jumpAction.triggered && _rigidbody.position.y < 1)
        {
            _rigidbody.AddForce(0, 300, 0);
            //_rigidbody.AddExplosionForce(5, new Vector3(0, 0, 0), 5);

        }


    }

    void Jump()
    {
        _rigidbody.linearVelocity = new(_rigidbody.linearVelocity.x, 10, _rigidbody.linearVelocity.z);
    }
}
