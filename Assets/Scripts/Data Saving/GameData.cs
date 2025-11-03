using System;
using System.Collections.Generic;

[Serializable]
public class GameData
{
    public int currentLevel;
    public List<RoomData> rooms = new List<RoomData>();
    public SerializableVector3 playerPosition;
    public List<ItemData> inventory = new List<ItemData>();
    public List<MonsterData> monsters = new List<MonsterData>();
}