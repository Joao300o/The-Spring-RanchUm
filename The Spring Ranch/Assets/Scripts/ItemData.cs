using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;

    public Sprite itemIcon;

    [TextArea]
    public string description;

    public int maxStack = 999;
}
