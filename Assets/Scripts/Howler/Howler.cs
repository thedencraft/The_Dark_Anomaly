using System;
using UnityEngine;
using UnityEngine.AI;

public class HowlerScript : MonoBehaviour
{
    public enum mode
    {
        Offline,
        Idle,
        Distracted,
        Hunt,
        Attack
    }

    public mode currentMode;
    private Transform _target;
    private NavMeshAgent _agent;
    private float followTimer;
    public float timer;
    public float damage;
    public bool touching;

    [Header("Speed")] public float walkingspeed;
    public float runningspeed;
    
    [Header("Sight")]
    public float viewRadius = 10f;     // How far enemy can see
    [Range(0, 360)]
    public float viewAngle = 45f;      // Cone angle
    public LayerMask targetMask;       // Which layers are considered "targets"
    public LayerMask obstacleMask;  

    void Start()
    {
        currentMode = mode.Idle;
        _agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (touching)
        {
            if (_target.gameObject.GetComponent<PlayerInfo>() != null)
            {
                _target.gameObject.GetComponent<PlayerInfo>().TakeDamage(damage);
            }
            else
            {
                if (_target.transform.parent != null && _target.transform.parent.GetComponent<PlayerInfo>() != null)
                {
                    _target.transform.parent.gameObject.GetComponent<PlayerInfo>().TakeDamage(damage);
                }
                else
                {
                    Debug.Log(this.transform.name + "Has no PlayerInfo script");
                }
            }
            
        }
        LineOfSight();
        switch (currentMode)
        {
            case mode.Offline:
                Console.WriteLine("Offline");
                break;
            case mode.Idle:
                Console.WriteLine("Idle");
                break;
            case mode.Distracted:
                _agent.destination = _target.position;
                _agent.speed = walkingspeed;
                break;
            case mode.Hunt:
                Console.WriteLine("Hunt");
                break;
            case mode.Attack:
                if (followTimer > 0)
                {
                    _agent.destination = _target.position;
                    _agent.speed = runningspeed;
                    followTimer -= Time.deltaTime;
                }
                else
                {
                    _target = null;
                }
                
                break;
        }
    }

    private void LineOfSight()
    {
        Collider[] targetsInView = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        foreach (Collider target in targetsInView)
        {
            Vector3 dirToTarget = (target.transform.position - transform.position).normalized;

            // Check if within cone
            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2f)
            {
                float distToTarget = Vector3.Distance(transform.position, target.transform.position);

                // Raycast to check for obstacles
                if (!Physics.Raycast(transform.position, dirToTarget, distToTarget, obstacleMask))
                {
                    // Enemy sees this object
                    Debug.Log("I see: " + target.gameObject.name + " | Tag: " + target.tag);
                    _target = target.transform;
                    //SwitchMode(mode.Hunt);
                    SwitchMode(mode.Attack);
                    followTimer = timer; 
                }
            }
        }
    }

    private void Jumpscare()
    {
        Debug.Log("Jumpscare, booo~ooo scary");
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 leftBoundary = DirFromAngle(-viewAngle / 2);
        Vector3 rightBoundary = DirFromAngle(viewAngle / 2);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * viewRadius);
    }

    Vector3 DirFromAngle(float angle)
    {
        angle += transform.eulerAngles.y;
        return new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0, Mathf.Cos(angle * Mathf.Deg2Rad));
    }

    public void SwitchMode(mode m)
    {
        currentMode = m;
        Console.WriteLine($"Switched to: {currentMode}");
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.transform.tag == "Player")
        {
            _target = other.transform;
            touching = true;
            if (other.gameObject.GetComponent<PlayerInfo>().health <= 0)
            {
                Jumpscare();
            }
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.transform.tag == "Player")
        {
            touching = false;
        }
    }
}
