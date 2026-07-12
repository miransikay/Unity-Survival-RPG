using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    public static PlacementSystem Instance { get; set; }

    public GameObject placementHoldingSpot; // Drag our construcionHoldingSpot or a new placementHoldingSpot
    public GameObject enviromentPlaceables;


    public bool inPlacementMode;
    [SerializeField] bool isValidPlacement;

    [SerializeField] GameObject itemToBePlaced;
    public GameObject inventoryItemToDestory;

    [SerializeField] GameObject placementModeUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void ActivatePlacementMode(string itemToPlace)
    {
        GameObject item = Instantiate(Resources.Load<GameObject>(itemToPlace));

        // Changing the name of the gameobject so it will not be (clone)
        item.name = itemToPlace;

        // Setting the item to be a child of our placement holding spot
        item.transform.SetParent(placementHoldingSpot.transform, false);

        // Saving a reference to the item we want to place
        itemToBePlaced = item;

        // Actiavting Construction mode
        inPlacementMode = true;
    }



    private void Update()
    {

        if (placementModeUI != null)
        {
            if (inPlacementMode)
            {
                placementModeUI.SetActive(true);
            }
            else
            {
                placementModeUI.SetActive(false);
            }
        }

        if (itemToBePlaced != null && inPlacementMode)
        {
            // FIX: Manually position the item on Ground or Foundation using Raycast
            // This ensures it doesn't snap to "Ground" layer only (Terrain) but also "Default" (Foundation)
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            // Use a broad raycast (all layers) to catch foundations even if on weird layers
            if (Physics.Raycast(ray, out RaycastHit hit, 20f))
            {
                // Check if we hit ground or foundation (checking parents too for composite objects)
                bool isGround = hit.transform.CompareTag("Ground");
                bool isFoundation = hit.transform.CompareTag("placedFoundation") ||
                                    (hit.transform.root != hit.transform && hit.transform.root.CompareTag("placedFoundation")) ||
                                    (hit.transform.parent != null && hit.transform.parent.CompareTag("placedFoundation"));

                if (isGround || isFoundation)
                {
                    // Calculate Offset to place ON TOP, not embedded
                    float yOffset = 0f;
                    PlacebleItem pItem = itemToBePlaced.GetComponent<PlacebleItem>();
                    if (pItem != null && pItem.solidCollider != null)
                    {
                         yOffset = pItem.solidCollider.bounds.extents.y;
                    } 
                    else if (itemToBePlaced.GetComponent<Collider>() != null)
                    {
                         yOffset = itemToBePlaced.GetComponent<Collider>().bounds.extents.y;
                    }

                    // Apply position with offset
                    itemToBePlaced.transform.position = hit.point + Vector3.up * yOffset;
                }
            }

            if (IsCheckValidPlacement())
            {
                isValidPlacement = true;
                itemToBePlaced.GetComponent<PlacebleItem>().SetValidColor();
            }
            else
            {
                isValidPlacement = false;
                itemToBePlaced.GetComponent<PlacebleItem>().SetInvalidColor();
            }
        }

        // Left Mouse Click to Place item
        if (Input.GetMouseButtonDown(0) && inPlacementMode && isValidPlacement)
        {
            PlaceItemFreeStyle();
            DestroyItem(inventoryItemToDestory);
        }

        // Cancel Placement                     //TODO - don't destroy the ui item until you actually placed it.
        if (Input.GetKeyDown(KeyCode.X) && inPlacementMode)
        {
            inventoryItemToDestory.SetActive(true);
            inventoryItemToDestory = null;
            DestroyItem(itemToBePlaced);
            itemToBePlaced = null;
            inPlacementMode = false;
        }
    }

    private bool IsCheckValidPlacement()
    {
        if (itemToBePlaced != null)
        {
            return itemToBePlaced.GetComponent<PlacebleItem>().isValidToBeBuilt;
        }

        return false;
    }

    private void PlaceItemFreeStyle()
    {
        // Setting the parent to be the root of our scene
        itemToBePlaced.transform.SetParent(enviromentPlaceables.transform, true);

        // Setting the default color/material
        itemToBePlaced.GetComponent<PlacebleItem>().SetDefaultColor();
        itemToBePlaced.GetComponent<PlacebleItem>().enabled = false;

        itemToBePlaced = null;

        StartCoroutine(delay());
    }

    IEnumerator delay()
    {
        yield return new WaitForSeconds(1f);
        inPlacementMode = false;
    }

    private void DestroyItem(GameObject item)
    {
        InventoryItem inventoryItem = item.GetComponent<InventoryItem>();
        if (inventoryItem != null)
        {
             // Get slot reference BEFORE anything else (item might be inactive/moved)
             InventorySlot slot = inventoryItem.GetComponentInParent<InventorySlot>();
             if (slot == null)
             {
                 // Try to find slot via slotList
                 foreach (var s in InventorySystem.Instance.slotList)
                 {
                     if (s.itemInSlot == inventoryItem)
                     {
                         slot = s;
                         break;
                     }
                 }
             }

             // Decrease amount
             inventoryItem.amountInInventory--;

             // If empty, destroy it
             if (inventoryItem.amountInInventory <= 0)
             {
                 if (slot != null) slot.itemInSlot = null;
                 DestroyImmediate(item);
             }
             else
             {
                 // Reactivate and update visual
                 item.SetActive(true);
                 if (slot != null) slot.UpdateItemInSlot();
             }
        }
        else
        {
             // Fallback if not an InventoryItem for some reason
             DestroyImmediate(item);
        }

        InventorySystem.Instance.ReCalculateList();
        CraftingSystem.Instance.RefreshNeededItems();
    }
}