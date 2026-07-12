using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    //public GameObject Item
    //{
    //    get
    //    {
    //        // Instead of just childCount, we check if any child has an InventoryItem component
    //        // This ignores numbers/icon UI elements that are part of the slot
    //        foreach (Transform child in transform)
    //        {
    //            if (child.GetComponent<InventoryItem>() != null)
    //            {
    //                return child.gameObject;
    //            }
    //        }
    //        return null;
    //    }
    //}

    public void OnDrop(PointerEventData eventData)
    {
        // 1. Slot dolu mu kontrol�
        if (transform.childCount <= 1 )
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.dropItemSound);
            InventoryItem inventoryItem = DragDrop.itemBeingDragged.GetComponent<InventoryItem>();

            // 2. QuickSlot Kontrol� ve Ku�anma Mant���
            bool isQuickSlot = transform.CompareTag("QuickSlot") || transform.name.Contains("QuickSlot");

            if (isQuickSlot)
            {
                // E�ya ku�an�labilir de�ilse i�lemi iptal et
                if (inventoryItem != null && !inventoryItem.isEquippable)
                {
                    return;
                }
                if (inventoryItem != null) inventoryItem.isNowEquipped = true;
                InventorySystem.Instance.ReCalculateList();
            }
            else
            {
                // Normal slot ise ku�anma durumunu kapat
                if (inventoryItem != null) inventoryItem.isNowEquipped = false;
                InventorySystem.Instance.ReCalculateList();
            }

            // 3. Objeyi Yerle�tirme (G�rseldeki ana k�s�m)
            DragDrop.itemBeingDragged.transform.SetParent(transform);
            DragDrop.itemBeingDragged.transform.localPosition = Vector2.zero; // G�rselde Vector2(0,0) kullan�lm��

            // �NEML�: Slotun 'Item' referans�n� atamay� unutma (G�rselde if(!Item) kontrol� buna ba�l�)
            // Item = DragDrop.itemBeingDragged; 

        }
        else // The slot is not empty
        {
            InventoryItem draggedItem = DragDrop.itemBeingDragged.GetComponent<InventoryItem>();

            if (draggedItem.thisName == GetStoredItem().thisName && IsLimitExceded(draggedItem) == false)
            {
                GetStoredItem().amountInInventory += draggedItem.amountInInventory;
                DestroyImmediate(DragDrop.itemBeingDragged);
            }
            else
            {
                DragDrop.itemBeingDragged.transform.SetParent(transform);
            }
        }
    }

    InventoryItem GetStoredItem()
    {
        return transform.GetChild(0).GetComponent<InventoryItem>();
    }

    bool IsLimitExceded(InventoryItem draggedItem)
    {
        if ((draggedItem.amountInInventory + GetStoredItem().amountInInventory) > InventorySystem.Instance.stackLimit)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}

