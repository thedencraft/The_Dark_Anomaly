using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    private ObjectPool pool;
    private Vector3 targetPoint;
    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetPool(ObjectPool objectPool)
    {
        pool = objectPool;
    }

    public void SetTarget(Vector3 target)
    {
        targetPoint = target;
        agent.SetDestination(targetPoint); // AI רףךא÷ רכÿץ
    }

    void Update()
    {
        // ‗ךשמ NPC לאיזו ה³ירמג המ צ³כ³
        if (!agent.pathPending && agent.remainingDistance <= 0.1f)
        {
            pool.ReturnObject(gameObject);
        }
    }
}
