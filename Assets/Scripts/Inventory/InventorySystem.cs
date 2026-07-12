using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; set; }
 
    public GameObject inventoryScreenUI;
    public List<InventorySlot> slotList=new List<InventorySlot>();
    public List<string> itemList=new List<string>();
    public GameObject itemToAdd;
    public InventorySlot whatSlotToEquip;
    public GameObject itemInfoUI;
    public bool isOpen;
    //public bool isFull;

    public GameObject pickupAlert;
    public TextMeshProUGUI pickupName;
    public Image pickupImage;

    public List<string> itemsPickedup;

    public int stackLimit = 3;



    public void Awake()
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
 
 
    void Start()
    {
        if (itemInfoUI != null)
        {
            itemInfoUI.SetActive(false);
        }
        
        isOpen = false;
        PopulateSlotList();
        Cursor.visible = false;
    }

    public void PopulateSlotList()
    {
        foreach (Transform child in inventoryScreenUI.transform)
        {
            if(child.CompareTag("Slot"))
            {
                InventorySlot slot = child.GetComponent<InventorySlot>();
                slotList.Add(slot);
            }
            
        }
    }
 
 
    void Update()
    {
 
        if (Input.GetKeyDown(KeyCode.Tab) && !isOpen && !ConstructionManager.Instance.inConstructionMode)
        {
            OpenUI();
            
 
        }
        else if (Input.GetKeyDown(KeyCode.Tab) && isOpen)
        {
            CloseUI();
        }
    }

    public void OpenUI()
    {
        inventoryScreenUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.DisableSelection();
            // Check if GetComponent is necessary, usually Instance IS the component.
            // SelectionManager.Instance.GetComponent<SelectionManager>().enabled = false; 
            // Simplified:
            SelectionManager.Instance.enabled = false;
        }
        else
        {
            // Debug.LogWarning("InventorySystem: SelectionManager.Instance is null! UI hiding might not work.");
        }

        if (itemInfoUI != null) itemInfoUI.SetActive(false);

        isOpen = true;
    }

    public void CloseUI()
    {
        inventoryScreenUI.SetActive(false);

        bool isCraftingOpen = CraftingSystem.Instance != null && CraftingSystem.Instance.isOpen;
        bool isStorageUIOpen = StorageManager.Instance != null && StorageManager.Instance.storageUIOpen;
        bool isCampfireUIOpen = CampfireUIManager.Instance != null && CampfireUIManager.Instance.isUiOpen;


        if (!isCraftingOpen && !isStorageUIOpen && !isCampfireUIOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (SelectionManager.Instance != null)
            {
                SelectionManager.Instance.EnableSelection();
                SelectionManager.Instance.enabled = true;
            }
        }

        if (itemInfoUI != null) itemInfoUI.SetActive(false);

        isOpen = false;
    }






    public void AddToInventory(string ItemName, bool shouldStack)
    {
        InventorySlot stack = CheckIfStackExists(ItemName);

        if (stack != null && shouldStack)
        {
            stack.itemInSlot.amountInInventory += 1;
            stack.UpdateItemInSlot();
        }
        else
        {
            whatSlotToEquip = FindNextEmptySlot();
            GameObject loadedObject = Resources.Load<GameObject>(ItemName);

            if (loadedObject == null)
            {
                Debug.LogError("ERROR: No object named '" + ItemName + "' found in Resources! Please check the spelling.");
                return;
            }

            itemToAdd = Instantiate(loadedObject, whatSlotToEquip.transform.position, whatSlotToEquip.transform.rotation);
            itemToAdd.transform.SetParent(whatSlotToEquip.transform);
            itemList.Add(ItemName);

            if (SaveManager.Instance != null && SaveManager.Instance.isLoading == false)
            {
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlaySound(SoundManager.Instance.pickupItemSound);
                }
            }
        }

        
        // Get sprite safely
        Sprite spriteToShow = null;
        if (stack != null && shouldStack)
        {
             // If stacked, get sprite from existing item in slot
             if(stack.itemInSlot != null) spriteToShow = stack.itemInSlot.GetComponent<Image>().sprite;
        }
        else if (itemToAdd != null)
        {
            // If new item, get sprite from it
            spriteToShow = itemToAdd.GetComponent<Image>().sprite;
        }

        if (spriteToShow != null)
        {
            TriggerPickupPopUp(ItemName, spriteToShow);
        }

        ReCalculateList();
        CraftingSystem.Instance.RefreshNeededItems();
    }

    private InventorySlot CheckIfStackExists(string itemName)
    {
        foreach (InventorySlot inventorySlot in slotList)
        {
            inventorySlot.UpdateItemInSlot();

            if (inventorySlot != null && inventorySlot.itemInSlot != null)
            {
                if (inventorySlot.itemInSlot.thisName == itemName
                    && inventorySlot.itemInSlot.amountInInventory < stackLimit)
                {
                    return inventorySlot;
                }
            }
        }
        return null;
    }



    public void TriggerPickupPopUp(string ItemName, Sprite itemSprite)
    {
        StartCoroutine(ShowPickupPopUp(ItemName, itemSprite));
    }

    private IEnumerator ShowPickupPopUp(string ItemName, Sprite itemSprite)
    {
        pickupAlert.SetActive(true);

        pickupName.text = ItemName;
        pickupImage.sprite = itemSprite;

        yield return new WaitForSeconds(1f); // Here you can change teh time it takes to disappear

        pickupAlert.SetActive(false);
    }


    public bool CheckSlotsAvailable(int emptyMeeded)
    {
        int emptyslot = 0;

        foreach(InventorySlot slot in slotList)
        {
            if (slot.transform.childCount <= 1) // Fixed: Was <= 0, but other methods use <= 1
            {
                emptyslot += 1;
            }
        }



        if(emptyslot >= emptyMeeded)
        {
            return true;
        }
        else
        {
            return false;

        }
        
    }

    public InventorySlot FindNextEmptySlot()
    {
        foreach (InventorySlot slot in slotList)
        {
            
            if (slot.transform.childCount <= 1) 
            {
                return slot;

            }
        }
        return new InventorySlot(); 
    }

    public bool CheckInventorySpace(string itemName, int quantityToCheck)
    {
        int availableSpace = 0;

        foreach (InventorySlot slot in slotList)
        {
            if (slot != null)
            {
                slot.UpdateItemInSlot(); // Ensure the slot data is up to date

                if (slot.itemInSlot != null && slot.itemInSlot.thisName == itemName)
                {
                    // Slot contains the item, check how much more can fit
                    if (slot.itemInSlot.amountInInventory < stackLimit)
                    {
                        availableSpace += (stackLimit - slot.itemInSlot.amountInInventory);
                    }
                }
                else if (slot.transform.childCount <= 1)
                {
                    // Slot is empty
                    availableSpace += stackLimit;
                }
            }
        }

        return availableSpace >= quantityToCheck;
    }

    public void RemoveItem(string itemName, int amountToRemove)
    {
        int remainingAmountToRemove = amountToRemove;

        // Iterate over the amount to remove
        while (remainingAmountToRemove != 0)
        {
            int previousRemainingAmount = remainingAmountToRemove;

            // Iterate over inventory slots
            foreach (InventorySlot slot in slotList)
            {
                // If the slot is not empty and contains the item we want to remove
                if (slot.itemInSlot != null && slot.itemInSlot.thisName == itemName)
                {
                    // Decrease the amount of the item in the slot
                    slot.itemInSlot.amountInInventory--;
                    remainingAmountToRemove--;

                    // Remove item from slot if its amount become zero
                    if (slot.itemInSlot.amountInInventory == 0)
                    {
                        Destroy(slot.itemInSlot.gameObject);
                        slot.itemInSlot = null;
                    }

                    break; // Exit the foreach loop if the item was found and removed
                }
            }

            // This should never happen, but we should check this to prevent an endless loop while in debug
            if (previousRemainingAmount == remainingAmountToRemove)
            {
                Debug.Log("Item not found or insufficient quantity in inventory");
                break;
            }

            ReCalculateList();
            CraftingSystem.Instance.RefreshNeededItems();
        } 
    }

    public void ReCalculateList()
    {
        itemList.Clear();

        foreach (InventorySlot inventorySlot in slotList)
        {
           
                InventoryItem item = inventorySlot.itemInSlot;

                if (item != null)
                {
                    if (item.amountInInventory > 0)
                    {
                        for (int i = 0; i < item.amountInInventory; i++)
                        {
                            itemList.Add(item.thisName);
                        }
                    }
                }
           
        }
    } 
}