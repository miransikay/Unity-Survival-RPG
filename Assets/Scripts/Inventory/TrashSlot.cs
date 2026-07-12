using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class TrashSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject trashAlertUI;

    private TextMeshProUGUI textToModify;

    public Sprite trash_closed;
    public Sprite trash_opened;

    private Image imageComponent;

    Button YesBTN, NoBTN;

    GameObject draggedItem
    {
        get
        {
            return DragDrop.itemBeingDragged;
        }
    }

    GameObject itemToBeDeleted;

    public string itemName
    {
        get
        {
            if (itemToBeDeleted == null) return "Unknown Item";
            string name = itemToBeDeleted.name;
            string toRemove = "(Clone)";
            string result = name.Replace(toRemove, "").Trim();
            return result;
        }
    }

    void Start()
    {
        // Safety check for image component
        Transform bgTransform = transform.Find("background");
        if (bgTransform != null)
        {
            imageComponent = bgTransform.GetComponent<Image>();
        }
        else
        {
            imageComponent = GetComponent<Image>(); // Fallback to self
        }

        InitializeUI();
    }

    private void InitializeUI()
    {
        if (trashAlertUI == null)
        {
            Debug.LogWarning("TrashSlot: trashAlertUI (DeletionAlert) is not assigned in the Inspector!");
            return;
        }

        // Robust child finding for Text
        Transform textTransform = trashAlertUI.transform.Find("Text");
        if (textTransform != null)
        {
            textToModify = textTransform.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            // Fallback: search all children for a TMP component
            textToModify = trashAlertUI.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        // Robust child finding for Yes button
        Transform yesTransform = trashAlertUI.transform.Find("yes");
        if (yesTransform != null)
        {
            YesBTN = yesTransform.GetComponent<Button>();
        }
        else
        {
            // Search by component if name-based find fails
            Button[] buttons = trashAlertUI.GetComponentsInChildren<Button>(true);
            if (buttons.Length > 0) YesBTN = buttons[0]; 
        }

        if (YesBTN != null)
        {
            YesBTN.onClick.RemoveAllListeners();
            YesBTN.onClick.AddListener(delegate { DeleteItem(); });
        }

        // Robust child finding for No button
        Transform noTransform = trashAlertUI.transform.Find("no");
        if (noTransform != null)
        {
            NoBTN = noTransform.GetComponent<Button>();
        }
        else
        {
            Button[] buttons = trashAlertUI.GetComponentsInChildren<Button>(true);
            if (buttons.Length > 1) NoBTN = buttons[1];
        }

        if (NoBTN != null)
        {
            NoBTN.onClick.RemoveAllListeners();
            NoBTN.onClick.AddListener(delegate { CancelDeletion(); });
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (draggedItem == null) return;

        InventoryItem invItem = draggedItem.GetComponent<InventoryItem>();
        if (invItem != null && invItem.isTrashable)
        {
            itemToBeDeleted = draggedItem;
            StartCoroutine(notifyBeforeDeletion());
        }
    }

    IEnumerator notifyBeforeDeletion()
    {
        if (trashAlertUI != null)
        {
            trashAlertUI.SetActive(true);
            if (textToModify != null)
            {
                textToModify.text = "Throw away this " + itemName + "?";
            }
        }
        yield return new WaitForSeconds(1f);
    }

    public void CancelDeletion()
    {
        if (imageComponent != null) imageComponent.sprite = trash_closed;
        if (trashAlertUI != null) trashAlertUI.SetActive(false);
    }

    public void DeleteItem()
    {
        if (imageComponent != null) imageComponent.sprite = trash_closed;
        
        if (itemToBeDeleted != null)
        {
            DestroyImmediate(itemToBeDeleted);
            InventorySystem.Instance.ReCalculateList();
            CraftingSystem.Instance.RefreshNeededItems();
        }

        if (trashAlertUI != null) trashAlertUI.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (draggedItem != null)
        {
            InventoryItem invItem = draggedItem.GetComponent<InventoryItem>();
            if (invItem != null && invItem.isTrashable && imageComponent != null)
            {
                imageComponent.sprite = trash_opened;
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (imageComponent != null)
        {
            imageComponent.sprite = trash_closed;
        }
    }
}