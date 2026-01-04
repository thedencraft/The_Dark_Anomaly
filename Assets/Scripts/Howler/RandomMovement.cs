using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI; //important


public class RandomMovement : MonoBehaviour
{
    public NavMeshAgent agent;
    public float range;
    public Transform centrePoint;
    public float delayBetweenMoves = 2f;

    // Animation setup
    public Animator animator;
    public AnimationClip[] idleClips;

    private bool isWaiting = false;
    private bool hasStartedMoving = false;

    private bool animatorAvailable = false;
    private bool idleClipsAvailable = false;
    private AnimationClip[] validIdleClips = null;

    void Start()
    {
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        animatorAvailable = animator != null;

        if (idleClips != null && idleClips.Length > 0)
        {
            List<AnimationClip> list = new List<AnimationClip>(idleClips.Length);
            foreach (var clip in idleClips)
            {
                if (clip != null)
                {
                    list.Add(clip);
                }
            }

            validIdleClips = list.Count > 0 ? list.ToArray() : null;
            idleClipsAvailable = validIdleClips != null && validIdleClips.Length > 0;
        }
        else
        {
            validIdleClips = null;
            idleClipsAvailable = false;
        }
    }

    void Update()
    {
        if (agent == null) return;

        if (!isWaiting && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            StartCoroutine(IdleThenMove());
        }
    }

    IEnumerator IdleThenMove()
    {
        isWaiting = true;

        if (hasStartedMoving && animatorAvailable && idleClipsAvailable)
        {
            if (agent != null)
            {
                agent.isStopped = true;
            }

            AnimationClip clip = null;
            if (validIdleClips != null && validIdleClips.Length > 0)
            {
                clip = validIdleClips[Random.Range(0, validIdleClips.Length)];
            }

            float waitTime = delayBetweenMoves;

            if (clip != null && clip.length > 0f)
            {

                try
                {
                    if (animator != null)
                    {
                        animator.Play(clip.name);
                    }
                }
                catch
                {
                    
                }

                waitTime = clip.length;
            }

            yield return new WaitForSeconds(waitTime);
        }
        else
        {
            yield return new WaitForSeconds(delayBetweenMoves);
        }

        Vector3 point;
        if (centrePoint != null && RandomPoint(centrePoint.position, range, out point))
        {
            Debug.DrawRay(point, Vector3.up, Color.blue, 1.0f);
            if (agent != null)
            {
                agent.isStopped = false;
                agent.SetDestination(point);
                hasStartedMoving = true;
            }
        }

        isWaiting = false;
    }

    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }

        result = Vector3.zero;
        return false;
    }
}
