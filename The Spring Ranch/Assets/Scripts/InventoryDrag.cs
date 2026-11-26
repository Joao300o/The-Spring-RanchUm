using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryDrag : MonoBehaviour,

    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public InventoryController inventory;
    public int slotIndex;

    private Image dragIcon;
    private Canvas canvas;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (inventory.slotItems[slotIndex] == null)
            return;

        // Cria o ícone que seguirá o mouse
        canvas = GetComponentInParent<Canvas>();

        GameObject iconObject = new GameObject("DragIcon");
        iconObject.transform.SetParent(canvas.transform, false);

        dragIcon = iconObject.AddComponent<Image>();
        dragIcon.sprite = inventory.slotItems[slotIndex].itemIcon;
        dragIcon.raycastTarget = false;

        RectTransform rect = dragIcon.rectTransform;
        rect.sizeDelta = new Vector2(50, 50);

        dragIcon.transform.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragIcon != null)
        {
            dragIcon.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragIcon == null)
            return;

        // Procura o slot onde o mouse foi solto
        GameObject target = eventData.pointerEnter;

        if (target != null)
        {
            InventoryDrag targetSlot =
                target.GetComponentInParent<InventoryDrag>();

            if (targetSlot != null)
            {
                inventory.MoveOrSwap(slotIndex, targetSlot.slotIndex);
            }
        }

        Destroy(dragIcon.gameObject);
        dragIcon = null;
    }
}
