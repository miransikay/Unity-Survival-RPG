using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public bool playerInRange;
    public string ItemName;

    public string GetItemName()
    {
        return ItemName;
    }

    public void PickupItem()
    {
        // Envanter dolu değilse ekle
        if (InventorySystem.Instance.CheckSlotsAvailable(1))
        {

            InventorySystem.Instance.AddToInventory(ItemName, true);

            InventorySystem.Instance.itemsPickedup.Add(gameObject.name);
            // Destroy the object (removes only this object)
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Envanter dolu!");
        }
    }
}