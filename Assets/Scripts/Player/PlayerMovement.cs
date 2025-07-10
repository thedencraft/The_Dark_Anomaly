using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float _walkSpeed, _runSpeed, _crouchSpeed;
   public float _speed;
   public Transform _orientation;
   public float _groundDrag;
   
   [Header("Jump")]
   public float _jumpForce, _jumpCooldown, _airMultiplier;
   bool _canJump;
   
   [Header("Keybinds")]
   public KeyCode _jumpKey = KeyCode.Space;
   public KeyCode _crouchKey = KeyCode.LeftControl;
   public KeyCode _runKey = KeyCode.LeftShift;
   
   [Header("Ground Check")] 
   public Transform _groundCheck;
   public float _groundDistance;
   public LayerMask _groundLayer;
   public bool _isGrounded;
   
   float horizontalInput , verticalInput;
   Vector3 _moveDirection;
   private Rigidbody _rigidbody;
    void Start()
    {
        _canJump = true;
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
    }

    private void Update()
    {
        //Ground check
        _isGrounded = Physics.CheckSphere(_groundCheck.position, _groundDistance, _groundLayer); 
        
        MyInput();
        SpeedCap();
        
        //Handle drag
        if(_isGrounded) _rigidbody.linearDamping = _groundDrag;
        else _rigidbody.linearDamping = 0;
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(_crouchKey)) _speed = _crouchSpeed;
        else if (Input.GetKey(_runKey)) _speed = _runSpeed;
        else _speed = _walkSpeed;

        if (Input.GetKey(_jumpKey) && _canJump && _isGrounded)
        {
            _canJump = false;
            Jump();
            Invoke(nameof(ResetJump), _jumpCooldown);
        }
    }

    private void Movement()
    {
        //Calculating movement direction
        _moveDirection = _orientation.forward * verticalInput + _orientation.right * horizontalInput;

        //On ground
        if (_isGrounded) _rigidbody.AddForce(_moveDirection.normalized * (_speed * 10), ForceMode.Force);
        
        //In air
        else if(!_isGrounded) _rigidbody.AddForce(_moveDirection.normalized * (_speed * 10 * _airMultiplier), ForceMode.Force);
    }

    private void SpeedCap()
    {
        Vector3 flatVelocity = new Vector3(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z);
        
        //Limits velocity if needed
        if (flatVelocity.magnitude > _speed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * _speed;
            _rigidbody.linearVelocity = new Vector3(limitedVelocity.x, _rigidbody.linearVelocity.y, limitedVelocity.z);
        }
    }


    private void Jump()
    {
        //Reset Y velocity
        _rigidbody.linearVelocity = new Vector3(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z);
        _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        _canJump = true;
    }
}
