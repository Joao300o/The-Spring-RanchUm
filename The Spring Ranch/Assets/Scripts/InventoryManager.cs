using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public int inventorySize = 20;
    public ItemData testItem;

    public List<InventoryItem> items = new List<InventoryItem>();

    private void Start()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        items.Clear();

        for (int i = 0; i < inventorySize; i++)
        {
            items.Add(null);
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

        // 2. Procurar slots vazios
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null)
            {
                int amountToAdd =
                    Mathf.Min(itemData.maxStack, amount);

                items[i] = new InventoryItem(itemData, amountToAdd);

                amount -= amountToAdd;

                if (amount <= 0)
                    return;
            }
        }

        // 3. Verificar se sobraram itens
        if (amount > 0)
        {
            Debug.Log("Inventário cheio! Itens restantes: " + amount);
        }
    }

    [ContextMenu("Testar Adicao de Trigo")]
    private void TestAddItem()
    {
        Debug.Log("O TESTE FOI EXECUTADO!");

        AddItem(testItem, 50);

        Debug.Log("Metodo AddItem executado!");
    }


}