using System;
using UnityEngine;

[Serializable]
public class ItemConfig
{
    public ItemType type;
    public GameObject prefab;
    public int weight = 0;
    public int minCount = 0;
    public int maxCount = 0;
    public float spacing = 1.0f;
}

public enum ItemType
{
    Apple = 0,
    Icon = 1,
}
