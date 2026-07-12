using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlot : MonoBehaviour
{
    public TextMeshProUGUI amountTXT;
    public InventoryItem itemInSlot;

    private void Update()
    {
        InventoryItem item = CheckInventoryItem();

        if (item != null)
        {
            itemInSlot = item;
        }
        else
        {
            itemInSlot = null;
        }

        if (itemInSlot != null)
        {
            amountTXT.gameObject.SetActive(true);
            amountTXT.text = $"{itemInSlot.amountInInventory}";
            amountTXT.transform.SetAsLastSibling();
        }
        else
        {
            amountTXT.gameObject.SetActive(false);
        }

    }

    private InventoryItem CheckInventoryItem()
    {
        foreach (Transform child in transform)
        {
            // Komponenti bir kez alýp deðiþkene atýyoruz
            InventoryItem item = child.GetComponent<InventoryItem>();
            if (item != null)
            {
                return item;
            }
        }
        return null;
    }

    public void UpdateItemInSlot()
    {
        itemInSlot = CheckInventoryItem() ;
    }


}
