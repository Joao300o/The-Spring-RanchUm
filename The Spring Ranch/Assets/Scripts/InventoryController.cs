using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryController : MonoBehaviour
{
    public Image[] sloatImage;
    public TextMeshProUGUI[] slotAmountText;   // um texto por slot, pra mostrar a quantidade
    public Objects[] slotItems;
    public int[] slotAmount;
    public Objects wheatItem;



    public void GiveMeWheat()
    {
        for (int i = 0; i < slotItems.Length; i++)
        {
            if (slotItems[i] == wheatItem)
            {
                slotAmount[i]++;
                sloatImage[i].sprite = wheatItem.itemIcon;
                slotAmountText[i].text = slotAmount[i].ToString();   // atualiza o texto visualmente
                Debug.Log($"Coletou {wheatItem.itemName}! Quantidade atual: {slotAmount[i]}");
                break;
            }
        }
    }

    public void MoveOrSwap(int from, int to)
    {
        if (from == to)
            return;

        // Guarda temporariamente o item e sua quantidade
        Objects tempItem = slotItems[from];
        int tempAmount = slotAmount[from];

        // Coloca o item de origem no destino
        slotItems[from] = slotItems[to];
        slotAmount[from] = slotAmount[to];

        // Coloca o item do destino na origem
        slotItems[to] = tempItem;
        slotAmount[to] = tempAmount;

        // Atualiza a interface dos dois slots
        UpdateSlotVisual(from);
        UpdateSlotVisual(to);
    }

    public void UpdateSlotVisual(int index)
    {
        if (slotItems[index] == null)
        {
            sloatImage[index].sprite = null;
            sloatImage[index].enabled = false;
            slotAmountText[index].text = "";
            return;
        }

        sloatImage[index].enabled = true;
        sloatImage[index].sprite = slotItems[index].itemIcon;
        slotAmountText[index].text = slotAmount[index].ToString();
    }

}