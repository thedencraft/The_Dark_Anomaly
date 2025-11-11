using UnityEngine;

public class MonsterAI : MonoBehaviour
{
    // Додати цей скрипт усім монстрам та поставити тег "Monster"
    // Гравець ж має мати тег "Player"

    public bool isAggravated = false;

    // Для прикладу - перемикання стану
    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, GameObject.FindGameObjectWithTag("Player").transform.position);
        isAggravated = distanceToPlayer < 5f;
    }
}