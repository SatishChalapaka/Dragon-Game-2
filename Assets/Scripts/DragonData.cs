
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewDragonData",
    menuName = "Dragon Fury/Dragon Data"
)]
public class DragonData : ScriptableObject
{
    [Header("Dragon Information")]
    public string dragonID;
    public string dragonName;

    [TextArea]
    public string description;

    [Header("Dragon Prefab")]
    public GameObject dragonPrefab;

    [Header("Collection")]
    public Sprite dragonIcon;
    public bool unlockedByDefault = false;

    [Header("Dragon Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 10f;
    public float damage = 20f;
}
