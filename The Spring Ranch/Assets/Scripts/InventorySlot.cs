
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;

        if (dropped == null)
            return;

        DraggableItem draggableItem = dropped.GetComponent<DraggableItem>();

        if (draggableItem == null)
            return;

        // Verifica se o slot está vazio
        if (transform.childCount == 0)
        {
            draggableItem.parentAfterDrag = transform;
        }
    }
}
