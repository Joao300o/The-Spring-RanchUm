
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public int inventorySize = 20;
    public ItemData testItem;

    public List<InventoryItem> items = new List<InventoryItem>();

    private void Awake()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        items.Clear();

        for (int i = 0; i < inventorySize; i++)
        {
            items.Add(new InventoryItem(null, 0));
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("Quantidade de slots: " + items.Count);
        }
    }


    public void AddItem(ItemData itemData, int amount)
    {
        if (itemData == null)
        {
            Debug.LogError("O ItemData não foi atribuído!");
            return;
        }

        if (amount <= 0)
            return;

        // 1. Procurar pilhas existentes do mesmo item
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null &&
                items[i].itemData == itemData &&
                items[i].quantity < itemData.maxStack)
            {
                int spaceAvailable =
                    itemData.maxStack - items[i].quantity;

                int amountToAdd =
                    Mathf.Min(spaceAvailable, amount);

                items[i].quantity += amountToAdd;
                amount -= amountToAdd;

                if (amount <= 0)
                    return;
            }
        }

        // 2. Procurar espaços vazios
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null && items[i].itemData == null)
            {
                int amountToAdd =
                    Mathf.Min(itemData.maxStack, amount);

                items[i].itemData = itemData;
                items[i].quantity = amountToAdd;

                amount -= amountToAdd;

                if (amount <= 0)
                    return;
            }
        }

        // 3. Verificar se sobraram itens
        if (amount > 0)
        {
            Debug.LogWarning(
                "Inventário cheio! Itens restantes: " + amount
            );
        }
    }


    [ContextMenu("Testar Adicao de Trigo")]
    private void TestAddItem()
    {
        Debug.Log("Iniciando teste...");

        AddItem(testItem, 50);

        if (items[0] != null && items[0].itemData != null)
        {
            Debug.Log("Item: " + items[0].itemData.itemName);
            Debug.Log("Quantidade: " + items[0].quantity);
        }
        else
        {
            Debug.LogWarning("O primeiro slot continua vazio!");
        }
    }
}
