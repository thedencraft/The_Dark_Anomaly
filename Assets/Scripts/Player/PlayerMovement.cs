using Mirror;
using TMPro.EditorUtilities;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public Transform orientation;
    [Header("Movement")]
    public float walkSpeed;
    public float runSpeed;
    public float crouchSpeed;

    private float _speed;
   public float groundDrag;
   public float staminaMultiplier;
   
   [Header("Jump")]
   public float jumpForce;
   public float jumpCooldown;
   public float airMultiplier;

   bool _canJump;
   
   [Header("Keybinding")]
   public KeyCode jumpKey = KeyCode.Space;
   public KeyCode crouchKey = KeyCode.LeftControl;
   public KeyCode runKey = KeyCode.LeftShift;
   
   [Header("Ground Check")] 
   public Transform groundCheck;
   public float groundDistance;
   public LayerMask groundLayer;
   public bool isGrounded;
   bool wasGrounded;


   [Header("Effects")] 
   [SerializeField] private GameObject Model;
   [Header("Camera Effects")]
   [SerializeField] Transform cameraBob;

   private float bobbingRate;
   public float idleBobbingRate;
   public float walkBobbingRate;
   public float runBobbingRate;
   public float crouchBobbingRate;
   private float bobbingOffset;
   public float idleBobbingOffset;
   public float walkBobbingOffset;
   public float runBobbingOffset;
   public float crouchBobbingOffset;

   public float landingKick;

   [Header("Sounds")]
   [Header("Footsteps")]
   public AudioClip[] carpetFootStepSounds;
   private float _footstepTimeOut;
   [Header("Jumping")]
   public AudioClip[] carpetJumpSounds;
   [Header("Landing")] 
   public AudioClip[] carpetLandingSounds;
   [Header("Other")] 
   public AudioSource breathingAudio;
   public ObjectPool soundPool;
   public float FootstepTimeOut;
   
   float horizontalInput , verticalInput;
   Vector3 _moveDirection;
   private Rigidbody _rigidbody;
   PlayerInfo _playerInfo;
   private GameObject soundObject;
   
    void Start()
    {
        if(!isLocalPlayer)
        {
            Model.SetActive(true);
            return;
        }
        
        Model.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        _canJump = true;
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
        _playerInfo = GetComponent<PlayerInfo>();
        
        soundPool = GameObject.FindGameObjectWithTag("SoundPool").GetComponent<ObjectPool>();

        if (Camera.main != null)
        {
            Camera.main.GetComponent<PlayerCamera>()._orientation = orientation;
            Camera.main.GetComponent<MoveCamera>()._cameraPosition = transform.GetChild(2).transform.GetChild(0).transform;
            Camera.main.GetComponent<PlayerCamera>()._active = true;
        }
    }

    private void Update()
    {
        if(!isLocalPlayer) return;
        
        _footstepTimeOut -= (_footstepTimeOut<=0) ? 0 : Time.deltaTime;
        
        //Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer); 
        
        MyInput();
        SpeedCap();
        
        //Handle drag
        if(isGrounded) _rigidbody.linearDamping = groundDrag;
        else _rigidbody.linearDamping = 0;
    }

    private void FixedUpdate()
    {
        if(!isLocalPlayer) return;
        Movement();
        HandleCameraEffects();
        if(_playerInfo.stamina <= 10 && !breathingAudio.isPlaying) breathingAudio.Play(); else if(_playerInfo.stamina > 50 && breathingAudio.isPlaying) breathingAudio.Stop();
    }

    private void LateUpdate()
    {
        if(!isLocalPlayer) return;
        if (_playerInfo._moving)
        {
            if (Input.GetKey(runKey))
            {
                bobbingRate = runBobbingRate;
                bobbingOffset = runBobbingOffset;
            } else if (Input.GetKey(crouchKey))
            {
                bobbingRate = crouchBobbingRate;
                bobbingOffset = crouchBobbingOffset;
            }
            else
            {
                bobbingRate = walkBobbingRate;
                bobbingOffset = walkBobbingOffset;
            }
        }
        else
        {
            bobbingRate = idleBobbingRate;
            bobbingOffset = idleBobbingOffset;
        }
        
        
        Vector3 targetHeadPosition =
            Vector3.up * 0 +
            Vector3.up * (Mathf.PingPong(Time.time * bobbingRate, bobbingOffset) - bobbingOffset * 0.5f);

        cameraBob.localPosition = Vector3.Lerp(
            cameraBob.localPosition,
            targetHeadPosition,
            0.1f
        );
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(crouchKey))
        {
            _speed = crouchSpeed;
        }
        else if (Input.GetKey(runKey) && _playerInfo.stamina > 0 && _playerInfo._moving)
        {
            _speed = runSpeed;
            _playerInfo.stamina -= Time.deltaTime * staminaMultiplier;
            _playerInfo._running = true;
        }
        else
        {
            _speed = walkSpeed;
            _playerInfo._running = false;
        }

        if (Input.GetKey(jumpKey) && _canJump && isGrounded)
        {
            _canJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void Movement()
    {
        //Calculating movement direction
        _moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        
        _playerInfo._moving = _moveDirection != Vector3.zero;

        //Creating the footstep sound for entities to "hear", to use the sound just make on collider enter and check for the tag "Sound"
        if (_playerInfo._moving && isGrounded && _footstepTimeOut <= 0)
        {
            AudioClip soundClip = carpetFootStepSounds[Random.Range(0, carpetFootStepSounds.Length)];
            _footstepTimeOut = (_speed == walkSpeed) ? FootstepTimeOut : FootstepTimeOut * (walkSpeed / runSpeed);
            CreateSound("FootstepSound", soundClip);
        }
        
        //On ground
        if (isGrounded) _rigidbody.AddForce(_moveDirection.normalized * (_speed * 10), ForceMode.Force);
        
        //In air
        else if(!isGrounded)
        {
            _rigidbody.AddForce(_moveDirection.normalized * (_speed * 10 * airMultiplier), ForceMode.Force);
        }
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

    private void CreateSound(string title, AudioClip audioClip)
    { 
        if (soundPool.leftObjectsToCreate > 0 || soundPool.Pool.CountInactive > 0)
        {
            GameObject tempSound = soundPool.Pool.Get();
            tempSound.transform.position = transform.position;
            tempSound.name = title;
            tempSound.GetComponent<AudioSource>().clip = audioClip;
            tempSound.GetComponent<AudioSource>().Play();
            tempSound.GetComponent<SphereCollider>().radius = tempSound.GetComponent<AudioSource>().volume * 0.5f;
            StartCoroutine(ReturnAfter(audioClip.length, tempSound));
        }
        Debug.Log("Sound Object Created Left: " + soundPool.leftObjectsToCreate);

    }


    private void Jump()
    {
        //Reset Y velocity
        _rigidbody.linearVelocity = new Vector3(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z);
        _rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        
        //Creating the jumping sound for entities to "hear", to use the sound just make on collider enter and check for the tag "Sound"
        CreateSound("JumpSound", carpetJumpSounds[Random.Range(0, carpetJumpSounds.Length)]);
    }

    private void ResetJump()
    {
        _canJump = true;
    }
    
    void HandleCameraEffects()
    {
        Vector3 bobOffset = Vector3.zero;

        if (isGrounded && _playerInfo._moving)
        {
            float rate = Input.GetKey(runKey) ? runBobbingRate : walkBobbingRate;
            float amount = Input.GetKey(runKey) ? runBobbingOffset : walkBobbingOffset;
            bobOffset.y = Mathf.Sin(Time.time * rate) * amount;
        }

        if (!wasGrounded && isGrounded)
        {
            landingKick = -0.12f;
        }

        landingKick = Mathf.Lerp(landingKick, 0f, Time.deltaTime * 8f);
        bobOffset.y += landingKick;

        cameraBob.localPosition = Vector3.Lerp(
            cameraBob.localPosition,
            bobOffset,
            0.15f
        );

        wasGrounded = isGrounded;

    }
    
    void OnCollisionEnter(Collision collision)
    {
        float impactForce = collision.impulse.magnitude / Time.fixedDeltaTime;

        if (impactForce > 7f)
        {
            CreateSound("LandingSound", carpetLandingSounds[Random.Range(0, carpetLandingSounds.Length)]);
        }
    }

    private System.Collections.IEnumerator ReturnAfter(float delay, GameObject obj)
    {
        yield return new WaitForSeconds(delay);
        soundPool.Pool.Release(obj); // release back to pool
    }
}
