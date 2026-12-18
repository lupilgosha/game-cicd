using UnityEngine;

public enum ItemKind { Cabbage, Repair }

[CreateAssetMenu(fileName = "ItemData", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public ItemKind kind;
    [Min(1)] public int repairAmount = 20;
}
