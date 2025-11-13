using Mirror;
using UnityEngine;
public class PlayerMovement : NetworkBehaviour
{
    public Transform orientation;
    [Header("Movement")]
    public float _walkSpeed, _runSpeed, _crouchSpeed;
   private float _speed;
   public Transform _orientation;
   public float _groundDrag;
   public float _staminaMultiplier;
   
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
   private bool _isGrounded;

   [Header("Other")] public ObjectPool SoundPool;
   
   float horizontalInput , verticalInput;
   Vector3 _moveDirection;
   private Rigidbody _rigidbody;
   PlayerInfo _playerInfo;
   private GameObject soundObject;
   
    void Start()
    {
        if(!isLocalPlayer) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _canJump = true;
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
        _playerInfo = GetComponent<PlayerInfo>();
        SoundPool = GameObject.FindGameObjectWithTag("SoundPool").GetComponent<ObjectPool>();
        Camera.main.GetComponent<PlayerCamera>()._orientation = orientation;
        Camera.main.GetComponent<MoveCamera>()._cameraPosition = transform.GetChild(2).transform;
        Camera.main.GetComponent<PlayerCamera>()._active = true;
    }

    private void Update()
    {
        if(!isLocalPlayer) return;
        
        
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

        if (Input.GetKey(_crouchKey))
        {
            _speed = _crouchSpeed;
        }
        else if (Input.GetKey(_runKey) && _playerInfo.stamina > 0 && _playerInfo._moving)
        {
            _speed = _runSpeed;
            _playerInfo.stamina -= Time.deltaTime * _staminaMultiplier;
            _playerInfo._running = true;
        }
        else
        {
            _speed = _walkSpeed;
            _playerInfo._running = false;
        }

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
        
        _playerInfo._moving = _moveDirection != Vector3.zero;

        //Creating the footstep sound for entities to "hear", to use the sound just make on collider enter and check for the tag "Sound"
        if (_playerInfo._moving)
        {
            CreateSound("FootstepSound");
        }
        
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

    private void CreateSound(string _name)
    {
        if (SoundPool.leftObjectsToCreate > 0 || SoundPool.Pool.CountInactive > 0)
        {
            GameObject soundObject = SoundPool.Pool.Get();
            soundObject.transform.position = transform.position;
            soundObject.name = _name;
            soundObject.GetComponent<SphereCollider>().radius = _speed / _walkSpeed * 2;
            StartCoroutine(ReturnAfter(2.5f, soundObject));
        }
        Debug.Log("Sound Object Created Left: " + SoundPool.leftObjectsToCreate);
    }


    private void Jump()
    {
        //Reset Y velocity
        _rigidbody.linearVelocity = new Vector3(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z);
        _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        
        //Creating the jumping sound for entities to "hear", to use the sound just make on collider enter and check for the tag "Sound"
        CreateSound("JumpSound");
    }

    private void ResetJump()
    {
        _canJump = true;
    }
    
    private System.Collections.IEnumerator ReturnAfter(float delay, GameObject obj)
    {
        yield return new WaitForSeconds(delay);
        SoundPool.Pool.Release(obj); // release back to pool
    }
}
