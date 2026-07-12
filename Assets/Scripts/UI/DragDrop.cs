using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
 
public class DragDrop : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
 
    [SerializeField] private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
 
    public static GameObject itemBeingDragged;
    Vector3 startPosition;
    Transform startParent;
    
 
 
 
    private void Awake()
    {
        
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
 
    }
 
 
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Debug.Log("OnBeginDrag");

        // Ensure canvas is assigned
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }

        canvasGroup.alpha = .6f;
        //So the ray cast will ignore the item itself.
        canvasGroup.blocksRaycasts = false;
        startPosition = transform.position;
        startParent = transform.parent;

        // Parent to the canvas to stay on top
        if (canvas != null)
        {
            transform.SetParent(canvas.transform, true);
        }
        else
        {
            transform.SetParent(transform.root);
        }

        // Reset scale to avoid shrinking errors across different UI containers
        transform.localScale = Vector3.one;
        
        itemBeingDragged = gameObject;
    }
 
    public void OnDrag(PointerEventData eventData)
    {
        //So the item will move with our mouse (at same speed)  and so it will be consistant if the canvas has a different scale (other then 1);
        rectTransform.anchoredPosition += eventData.delta;
 
    }
 
 
 
    public void OnEndDrag(PointerEventData eventData)
    {
        var tempItemReference = itemBeingDragged;
        itemBeingDragged = null;

        if (tempItemReference.transform.parent == canvas.transform)
        {
            

            tempItemReference.SetActive(false);

            AlertDialogManager dialogManager = FindObjectOfType<AlertDialogManager>();

            dialogManager.ShowDialog("Do you want to drop this item?", (response) =>
            {
                if (response) // if true
                {
                    DropItemIntoTheWorld(tempItemReference);
                }
                else // if false
                {
                    CancelDragging(tempItemReference);
                }

               
            });
        }

        if (tempItemReference.transform.parent == startParent)
        {
            CancelDragging(tempItemReference);
        }

        if (tempItemReference.transform.parent != canvas.transform
            && tempItemReference.transform.parent != startParent)
        {
            if (tempItemReference.transform.parent.childCount > 2)
            {
                CancelDragging(tempItemReference);
                Debug.Log("Was not accepted into this slot");
            }
            else
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    DivideStack(tempItemReference);
                }


                Debug.Log("Should be moved to another slot");
            }
        }

        // Debug.Log("OnEndDrag");
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }

    private void DivideStack(GameObject tempItemReference)
    {
        InventoryItem item = tempItemReference.GetComponent<InventoryItem>();
        if (item.amountInInventory > 1)
        {
            item.amountInInventory -= 1;
            InventorySystem.Instance.AddToInventory(item.thisName, false);
        }
    }



    void CancelDragging(GameObject tempItemReference)
    {
        transform.SetParent(startParent);
        transform.localPosition = Vector3.zero;

        tempItemReference.SetActive(true);
    }


    private void DropItemIntoTheWorld(GameObject tempItemReference)
    {
        // Get clean name
        string cleanName = tempItemReference.name.Split(new string[] { "(Clone)" }, StringSplitOptions.None)[0];

        // Instantiate item - try multiple naming patterns
        GameObject loadedObject = Resources.Load<GameObject>(cleanName + "_Model");
        
        // Fallback: Try "ItemModel" pattern
        if (loadedObject == null)
        {
            loadedObject = Resources.Load<GameObject>(cleanName + "Model");
        }
        
        // Fallback: Try bare name
        if (loadedObject == null)
        {
            loadedObject = Resources.Load<GameObject>(cleanName);
        }

        if (loadedObject == null)
        {
            Debug.LogError($"[DragDrop] ERROR: '{cleanName}' prefab not found! (_Model, Model, veya bare)");
            CancelDragging(tempItemReference); // İşlemi iptal et
            return;
        }

        GameObject item = Instantiate(loadedObject);

        item.transform.position = Vector3.zero;
        var dropSpawnPosition = PlayerState.Instance.playerBody.transform.Find("DropSpawn").transform.position;
        item.transform.localPosition = new Vector3(dropSpawnPosition.x, dropSpawnPosition.y, dropSpawnPosition.z);

        // Set instantiated item to be the child of [Items] object
        var itemsObject = FindObjectOfType<EnvironmentManager>().gameObject.transform.Find("[Items]");
        item.transform.SetParent(itemsObject.transform);

        // Delete item from inventory (or decrement stack)
        InventoryItem invItem = tempItemReference.GetComponent<InventoryItem>();
        if (invItem != null)
        {
            invItem.amountInInventory--;
            if (invItem.amountInInventory <= 0)
            {
                DestroyImmediate(tempItemReference.gameObject);
            }
            else
            {
                tempItemReference.SetActive(true);
                // Update visual number via parent slot
                InventorySlot slot = tempItemReference.GetComponentInParent<InventorySlot>();
                if (slot != null) slot.UpdateItemInSlot();
                // Return to start parent (inventory slot)
                tempItemReference.transform.SetParent(startParent);
                tempItemReference.transform.localPosition = Vector3.zero;
            }
        }
        else
        {
             DestroyImmediate(tempItemReference.gameObject);
        }

        InventorySystem.Instance.ReCalculateList();
        CraftingSystem.Instance.RefreshNeededItems();
    }


}