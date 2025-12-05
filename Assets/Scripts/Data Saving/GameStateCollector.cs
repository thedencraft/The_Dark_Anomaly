using UnityEngine;
using System.Collections.Generic;

public class GameStateCollector : MonoBehaviour
{
    public GameObject player;
    public SaveManager saveManager;
    public DFSRoomAreaGenerator roomAreaGenerator;

    public void CollectAndSave()
    {
        GameData data = new GameData();
        data.currentLevel = GetCurrentLevel();
        data.seed = roomAreaGenerator.seed;
        data.playerPosition = new SerializableVector3(player.transform.position);
        data.playerRotation = new SerializableQuaternion(player.transform.rotation);
        data.inventory = CollectInventory();
        data.monsters = CollectMonsters();

        saveManager.SaveGame(data);
        saveManager.LoadGame(player);
    }

    private int GetCurrentLevel()
    {
        return 1; // Замінити на реальне значення
    }

    private List<ItemData> CollectInventory()
    {
        List<ItemData> items = new List<ItemData>();
        Inventory inventory = player.GetComponent<Inventory>();
        foreach (var slot in inventory.slots)
        {
            items.Add(new ItemData
            {
                itemName = slot.itemName,
                quantity = slot.quantity,
                slotIndex = slot.index
            });
        }
        return items;
    }

    private List<MonsterData> CollectMonsters()
    {
        List<MonsterData> monsters = new List<MonsterData>();
        GameObject[] monsterObjects = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var monster in monsterObjects)
        {
            MonsterAI ai = monster.GetComponent<MonsterAI>();
            monsters.Add(new MonsterData
            {
                position = new SerializableVector3(monster.transform.position),
                isAggravated = ai.isAggravated
            });
        }
        return monsters;
    }
}