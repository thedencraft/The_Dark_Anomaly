using UnityEngine;
using System.Collections;

public class NPCSpawner : MonoBehaviour
{
    public ObjectPool npcPool;
    public Transform spawnPoint;
    public Transform targetPoint;

    public float minSpawnTime = 30f;
    public float maxSpawnTime = 90f;

    private bool goingToTarget = true;

    void Start()
    {
        // Проверка на null для npcPool, spawnPoint и targetPoint
        if (npcPool == null)
        {
            Debug.LogError("NPCSpawner: npcPool не назначен!");
            enabled = false;
            return;
        }
        if (spawnPoint == null)
        {
            Debug.LogError("NPCSpawner: spawnPoint не назначен!");
            enabled = false;
            return;
        }
        if (targetPoint == null)
        {
            Debug.LogError("NPCSpawner: targetPoint не назначен!");
            enabled = false;
            return;
        }
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            GameObject npc = npcPool.GetObject();
            if (npc == null)
            {
                Debug.LogWarning("NPCSpawner: npcPool вернул null объект!");
                continue;
            }

            NPC npcScript = npc.GetComponent<NPC>();
            if (npcScript == null)
            {
                Debug.LogWarning("NPCSpawner: у объекта NPC отсутствует компонент NPC!");
                continue;
            }
            npcScript.SetPool(npcPool);

            if (goingToTarget)
            {
                npc.transform.position = spawnPoint.position;
                npcScript.SetTarget(targetPoint.position);
            }
            else
            {
                npc.transform.position = targetPoint.position;
                npcScript.SetTarget(spawnPoint.position);
            }

            goingToTarget = !goingToTarget;
        }
    }
}
