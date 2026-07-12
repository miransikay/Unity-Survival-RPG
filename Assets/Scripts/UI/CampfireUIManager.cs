using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class CampfireUIManager : MonoBehaviour
{
    public static CampfireUIManager Instance { get; set; }

    public Button cookButton;
    public Button exitButton;

    public GameObject foodSlot;
    public GameObject fuelSlot;

    public GameObject campfirePanel;
    public bool isUiOpen;

    public Campfire selectedCampfire;

    public CookingData cookingData;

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

    private void Update()
    {
        if (FuelAndFoodAreValid())
            cookButton.interactable = true;
        else
            cookButton.interactable = false;
    }

    private bool FuelAndFoodAreValid()
    {
        InventoryItem fuel = fuelSlot.GetComponentInChildren<InventoryItem>();
        InventoryItem food = foodSlot.GetComponentInChildren<InventoryItem>();

        if (fuel != null && food != null)
        {
            if (cookingData.validFuels.Contains(fuel.thisName) &&
                cookingData.validFoods.Any(cookableFood => cookableFood.name == food.thisName))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    public void CookButtonPressed()
    {
        InventoryItem food = foodSlot.GetComponentInChildren<InventoryItem>();
        selectedCampfire.StartCooking(food);

        InventoryItem fuel = fuelSlot.GetComponentInChildren<InventoryItem>();

        // Consume Food
        ConsumeOrReturnItem(food);

        // Consume Fuel
        ConsumeOrReturnItem(fuel);

        CloseUI();
    }

    private void ConsumeOrReturnItem(InventoryItem item)
    {
        if (item == null) return;

        item.amountInInventory--;

        if (item.amountInInventory <= 0)
        {
            Destroy(item.gameObject);
        }
        else
        {
            ReturnToInventory(item);
        }
    }

    private void ReturnToInventory(InventoryItem item)
    {
        // Try to find an empty slot
        if (InventorySystem.Instance.CheckSlotsAvailable(1))
        {
            InventorySlot slot = InventorySystem.Instance.FindNextEmptySlot();
            // Check validity of the slot (FindNextEmptySlot returns 'new InventorySlot()' if not found, which is dangerous to use)
            // But CheckSlotsAvailable(1) ensures we have space, so we rely on that.
            // Ideally we check if slot.transform is valid just in case.
            
            if (slot != null && slot.gameObject != null) 
            {
                item.transform.SetParent(slot.transform);
                item.transform.localPosition = Vector3.zero;
                item.isNowEquipped = false;
                InventorySystem.Instance.ReCalculateList();
            }
            else
            {
                // Fallback drop if slot invalid
                DropItem(item);
            }
        }
        else
        {
            // Inventory full, drop item
            DropItem(item);
        }
    }

    private void DropItem(InventoryItem item)
    {
        item.transform.SetParent(null);
        
        // Position near player
        if (PlayerState.Instance != null && PlayerState.Instance.playerBody != null)
        {
            item.transform.position = PlayerState.Instance.playerBody.transform.position + Vector3.up;
        }
        
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb == null) rb = item.gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    public void OpenUI()
    {
        campfirePanel.SetActive(true);
        isUiOpen = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SelectionManager.Instance.DisableSelection();
        SelectionManager.Instance.GetComponent<SelectionManager>().enabled = false;

        InventorySystem.Instance.OpenUI();

    }

    public void CloseUI()
    {
        campfirePanel.SetActive(false);
        isUiOpen = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SelectionManager.Instance.EnableSelection();
        SelectionManager.Instance.GetComponent<SelectionManager>().enabled = true;
    }
}
