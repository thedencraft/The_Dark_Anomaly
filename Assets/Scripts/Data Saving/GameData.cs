using System;
using System.Collections.Generic;

[Serializable]
public class GameData
{
    public int currentLevel;
    public int seed;
    public SerializableVector3 playerPosition;
    public SerializableQuaternion playerRotation;
    public List<ItemData> inventory = new List<ItemData>();
    public List<MonsterData> monsters = new List<MonsterData>();
}