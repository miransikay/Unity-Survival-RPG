using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class InventoryItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    // --- Is this item trashable --- //
    public bool isTrashable;

    // --- Item Info UI --- //
    public GameObject itemInfoUI;

    private TextMeshProUGUI itemInfoUI_itemName;
    private TextMeshProUGUI itemInfoUI_itemDescription;
    private TextMeshProUGUI itemInfoUI_itemFunctionality;

    public string thisName, thisDescription, thisFunctionality;

    // --- Consumption --- //
    private GameObject itemPendingConsumption;
    public bool isConsumable;

    public float healthEffect;
    public float caloriesEffect;
    public float hydrationEffect;

    // --- Equipment --- //
    public bool isEquippable;
    private GameObject itemPendingEquipping;
    public bool isNowEquipped;

    public bool isSelected;

    public bool isUseable;

    public int amountInInventory = 1;


    private void Start()
    {
        InitializeUI();
    }

    private void InitializeUI()
    {
        // Use global reference from InventorySystem if available
        if (itemInfoUI == null && InventorySystem.Instance != null)
        {
            itemInfoUI = InventorySystem.Instance.itemInfoUI;
        }

        // Fallback: If still missing, try to find it by name
        if (itemInfoUI == null)
        {
            itemInfoUI = GameObject.Find("ItemInfoPanel");
        }

        // If still null, try finding it even if inactive (by searching the canvas)
        if (itemInfoUI == null && InventorySystem.Instance != null && InventorySystem.Instance.inventoryScreenUI != null)
        {
            // Assuming it's a sibling of the inventory screen or under the same parent
            Transform canvasTransform = InventorySystem.Instance.inventoryScreenUI.transform.parent;
            if (canvasTransform != null)
            {
                Transform found = canvasTransform.Find("ItemInfoPanel");
                if (found != null) itemInfoUI = found.gameObject;
            }
        }

        if (itemInfoUI != null)
        {
            // Try to find components safely if not already assigned
            if (itemInfoUI_itemName == null)
            {
                Transform nameTransform = itemInfoUI.transform.Find("itemName");
                if (nameTransform) itemInfoUI_itemName = nameTransform.GetComponent<TextMeshProUGUI>();
            }

            if (itemInfoUI_itemDescription == null)
            {
                Transform descTransform = itemInfoUI.transform.Find("itemDescription");
                if (descTransform) itemInfoUI_itemDescription = descTransform.GetComponent<TextMeshProUGUI>();
            }

            if (itemInfoUI_itemFunctionality == null)
            {
                Transform funcTransform = itemInfoUI.transform.Find("itemFunctionality");
                if (funcTransform) itemInfoUI_itemFunctionality = funcTransform.GetComponent<TextMeshProUGUI>();
            }

            // Ensure panel is inactive initially to fix the "Default Text" issue
            // We only do this in Start/Update for existing items
            if (InventorySystem.Instance != null && !InventorySystem.Instance.isOpen)
            {
                itemInfoUI.SetActive(false);
            }
        }
    }

    private void Update()
    {
        // Safety: If inventory screen is closed, hide info UI
        if (InventorySystem.Instance != null && !InventorySystem.Instance.isOpen)
        {
            if (itemInfoUI != null && itemInfoUI.activeSelf)
            {
                itemInfoUI.SetActive(false);
            }
        }
        else if (InventorySystem.Instance != null && InventorySystem.Instance.isOpen && itemInfoUI != null)
        {
            // If the inventory just opened but no one is hovering, we should ensure it starts hidden
        }

        if (isSelected)
        {
            gameObject.GetComponent<DragDrop>().enabled = false;
        }
        else
        {
            gameObject.GetComponent<DragDrop>().enabled = true;
        }
    }

    // Triggered when the mouse enters into the area of the item that has this script.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemInfoUI == null) InitializeUI(); // Try one more time to find it

        if (itemInfoUI != null)
        {
            itemInfoUI.SetActive(true);
            if (itemInfoUI_itemName) itemInfoUI_itemName.text = thisName;
            if (itemInfoUI_itemDescription) itemInfoUI_itemDescription.text = thisDescription;
            if (itemInfoUI_itemFunctionality) itemInfoUI_itemFunctionality.text = thisFunctionality;
        }
    }

    // Triggered when the mouse exits the area of the item that has this script.
    public void OnPointerExit(PointerEventData eventData)
    {
        if (itemInfoUI != null)
        {
            itemInfoUI.SetActive(false);
        }
    }

    // Triggered when the mouse is clicked over the item that has this script.
    public void OnPointerDown(PointerEventData eventData)
    {
        // Sadece Sağ Tık yapıldığında çalışır
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            // MANTIK A: Tüketilebilir eşya kontrolü
            if (isConsumable)
            {
                itemPendingConsumption = gameObject;
                consumingFunction(healthEffect, caloriesEffect, hydrationEffect);
            }

            // MANTIK B: Kuşanılabilir eşya kontrolü (Görselde eklenen kısım)
            // Eğer eşya kuşanılabilirse, şu an kuşanılmamışsa ve QuickSlotlarda yer varsa:
            if (isEquippable && isNowEquipped == false && EquipSystem.Instance.CheckIfFull() == false)
            {
                EquipSystem.Instance.AddToQuickSlots(gameObject);
                isNowEquipped = true;
            }

            if (isUseable)
            {
                ConstructionManager.Instance.itemToBeDestroyed = gameObject;
                gameObject.SetActive(false);
                UseItem();
            }
        }
    }

   

    // Triggered when the mouse button is released over the item that has this script.
    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log($"[InventoryItem] Right Click on: {gameObject.name}. isUseable: {isUseable}");

            if (isConsumable && itemPendingConsumption == gameObject)
            {
                if (amountInInventory > 1)
                {
                    amountInInventory--;
                }
                else
                {
                    DestroyImmediate(gameObject);
                }
                
                InventorySystem.Instance.ReCalculateList();
                CraftingSystem.Instance.RefreshNeededItems();
            }

            
        }
    }

    private void UseItem()
    {
        itemInfoUI.SetActive(false);

        InventorySystem.Instance.isOpen = false;
        InventorySystem.Instance.inventoryScreenUI.SetActive(false);

        CraftingSystem.Instance.isOpen = false;
        CraftingSystem.Instance.craftingScreenUI.SetActive(false);
        CraftingSystem.Instance.toolsScreenUI.SetActive(false);
        CraftingSystem.Instance.survivalScreenUI.SetActive(false);
        CraftingSystem.Instance.constructionScreenUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
         
        SelectionManager.Instance.EnableSelection();
        SelectionManager.Instance.enabled = true;

        switch (gameObject.name)
        {
            case "Foundation(Clone)":
            case "Foundation":
                ConstructionManager.Instance.itemToBeDestroyed = gameObject;
                ConstructionManager.Instance.ActivateConstructionPlacement("FoundationModel");
                break;
            case "Wall(Clone)":
            case "Wall":
                ConstructionManager.Instance.itemToBeDestroyed = gameObject;
                ConstructionManager.Instance.ActivateConstructionPlacement("WallModel");
                break;
            case "Door(Clone)":
            case "Door":
                ConstructionManager.Instance.itemToBeDestroyed = gameObject;
                ConstructionManager.Instance.ActivateConstructionPlacement("DoorModel");
                break;
            case "Ceiling(Clone)":
            case "Ceiling":
                ConstructionManager.Instance.itemToBeDestroyed = gameObject;
                ConstructionManager.Instance.ActivateConstructionPlacement("CeilingModel");
                break;
            case "StorageBox(Clone)":
            case "StorageBox":
                PlacementSystem.Instance.inventoryItemToDestory = gameObject;
                PlacementSystem.Instance.ActivatePlacementMode("StorageBoxModel");
                break;
            case "Campfire(Clone)":
            case "Campfire":
                PlacementSystem.Instance.inventoryItemToDestory = gameObject;
                PlacementSystem.Instance.ActivatePlacementMode("CampfireModel");
                break;
            case "Bed(Clone)":
                PlacementSystem.Instance.inventoryItemToDestory = gameObject;
                PlacementSystem.Instance.ActivatePlacementMode("BedModel");
                break;
            case "Bed":
                PlacementSystem.Instance.inventoryItemToDestory = gameObject;
                PlacementSystem.Instance.ActivatePlacementMode("BedModel");
                break;
            default:
                Debug.Log($"[InventoryItem] UseItem Switch DEFAULT hit. Name: {gameObject.name} does not match any case!");
                // do nothing
                break;
        }
    }

    private void consumingFunction(float healthEffect, float caloriesEffect, float hydrationEffect)
    {
        if (itemInfoUI != null)
        {
            itemInfoUI.SetActive(false);
        }

        healthEffectCalculation(healthEffect);
        caloriesEffectCalculation(caloriesEffect);
        hydrationEffectCalculation(hydrationEffect);
    }


    private static void healthEffectCalculation(float healthEffect)
    {
        // --- Health --- //

        float healthBeforeConsumption = PlayerState.Instance.currentHealth;
        float maxHealth = PlayerState.Instance.maxHealth;

        if (healthEffect != 0)
        {
            if ((healthBeforeConsumption + healthEffect) > maxHealth)
            {
                PlayerState.Instance.setHealth(maxHealth);
            }
            else
            {
                PlayerState.Instance.setHealth(healthBeforeConsumption + healthEffect);
            }
        }
    }


    private static void caloriesEffectCalculation(float caloriesEffect)
    {
        // --- Calories --- //

        float caloriesBeforeConsumption = PlayerState.Instance.currentCalories;
        float maxCalories = PlayerState.Instance.maxCalories;

        if (caloriesEffect != 0)
        {
            if ((caloriesBeforeConsumption + caloriesEffect) > maxCalories)
            {
                PlayerState.Instance.setCalories(maxCalories);
            }
            else
            {
                PlayerState.Instance.setCalories(caloriesBeforeConsumption + caloriesEffect);
            }
        }
    }


    private static void hydrationEffectCalculation(float hydrationEffect)
    {
        // --- Hydration --- //

        float hydrationBeforeConsumption = PlayerState.Instance.currentHydraPercent;
        float maxHydra = PlayerState.Instance.maxHydraPercent;

        if (hydrationEffect != 0)
        {
            if ((hydrationBeforeConsumption + hydrationEffect) > maxHydra)
            {
                PlayerState.Instance.setHydration(maxHydra);
            }
            else
            {
                PlayerState.Instance.setHydration(hydrationBeforeConsumption + hydrationEffect);
            }
        }
    }
}
