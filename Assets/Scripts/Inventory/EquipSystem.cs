using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class EquipSystem : MonoBehaviour
{
    public static EquipSystem Instance { get; set; }

    // -- UI -- //
    public GameObject quickSlotsPanel;

    public List<GameObject> quickSlotsList = new List<GameObject>();
    public List<string> itemList = new List<string>();

    public GameObject toolHolder;
    public GameObject numbersHolder;
    public int selectedNumber = -1;
    public GameObject selectedItem;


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


    private void Start()
    {
        PopulateSlotList();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectQuickSlot(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectQuickSlot(2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectQuickSlot(3);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SelectQuickSlot(4);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SelectQuickSlot(5);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SelectQuickSlot(6);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            SelectQuickSlot(7);
        }

    }

    void SelectQuickSlot(int number)
    {
        if (checkIfSlotIsFull(number) == true)
        {
            if(selectedNumber != number)
            {
                selectedNumber = number;

                if (selectedItem != null)
                {
                    InventoryItem prevItem = selectedItem.GetComponent<InventoryItem>();
                    if (prevItem != null) prevItem.isSelected = false;
                }

                selectedItem = GetSelectedItem(number);
                if (selectedItem != null)
                {
                    InventoryItem newItem = selectedItem.GetComponent<InventoryItem>();
                    if (newItem != null) newItem.isSelected = true;
                }

                SetEquippedModel(selectedItem);
                
                // Önce tüm slotlardaki yazıları gri yap
                if (numbersHolder != null)
                {
                    foreach (Transform child in numbersHolder.transform)
                    {
                        Transform textParams = child.Find("Text");
                         if (textParams != null)
                        {
                            // Try TMP first, then Text
                            TextMeshProUGUI tmpText = textParams.GetComponent<TextMeshProUGUI>();
                            if (tmpText != null) tmpText.color = Color.gray;
                            else 
                            { 
                                Text legacyText = textParams.GetComponent<Text>();
                                if (legacyText != null) legacyText.color = Color.gray;
                            }
                        }
                    }
                }

                // Sadece seçilen (basılan) numaranın yazısını beyaz yap
                if (numbersHolder != null)
                {
                    Transform numTrans = numbersHolder.transform.Find("number" + number);
                    if (numTrans != null)
                    {
                        Transform txtTrans = numTrans.Find("Text");
                        if (txtTrans != null)
                        {
                             TextMeshProUGUI tmpText = txtTrans.GetComponent<TextMeshProUGUI>();
                             if (tmpText != null) tmpText.color = Color.white;
                             else 
                             {
                                 Text legacyText = txtTrans.GetComponent<Text>();
                                 if (legacyText != null) legacyText.color = Color.white;
                             }
                        }
                    }
                }

            }
            else
            {
                selectedNumber = -1; // Corrected from selectedItem = -1
                
                if (selectedItem != null)
                {
                    InventoryItem prevItem = selectedItem.GetComponent<InventoryItem>();
                    if (prevItem != null) prevItem.isSelected = false;
                    selectedItem = null;
                }
                SetEquippedModel(null);

                if (numbersHolder != null)
                {
                    foreach (Transform child in numbersHolder.transform)
                    {
                        Transform textParams = child.Find("Text");
                         if (textParams != null)
                        {
                             TextMeshProUGUI tmpText = textParams.GetComponent<TextMeshProUGUI>();
                             if (tmpText != null) tmpText.color = Color.gray;
                             else 
                             {
                                 Text legacyText = textParams.GetComponent<Text>();
                                 if (legacyText != null) legacyText.color = Color.gray;
                             }
                        }
                    }
                }

            }
        }
    }
    internal object GetWeaponDamage()
    {
        if (selectedItem != null)
        {
            return selectedItem.GetComponent<Weapon>().weaponDamage;
        }
        else
        {
            return 0;

        }
    }
    internal bool IsHoldingWeapon()
    {
        if(selectedItem != null)
        {
            if(selectedItem.GetComponent<Weapon>() != null)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        else
        {
            return false;
        }

    }

    private void SetEquippedModel(GameObject selectedItem)
    {
        // 1. Elindeki mevcut modelleri temizle
        if (toolHolder != null)
        {
            foreach (Transform child in toolHolder.transform)
            {
                Destroy(child.gameObject);
            }
        }

        // 2. Instantiate and equip the new model
        if (selectedItem != null)
        {
            // İsimdeki (Clone) kısmını temizleyerek Resources klasöründen ana dosyayı bulur
            string selectedItemName = selectedItem.name.Replace("(Clone)", "").Trim();
            
            // Try multiple naming patterns: _Model, Model, bare name
            GameObject modelPrefab = Resources.Load<GameObject>(selectedItemName + "_Model");
            if (modelPrefab == null)
                modelPrefab = Resources.Load<GameObject>(selectedItemName + "Model");
            if (modelPrefab == null)
                modelPrefab = Resources.Load<GameObject>(selectedItemName);
            
            if (modelPrefab != null)
            {
                // Modeli oluştur (Instantiate) 
                // Prefabın aslına dokunmuyoruz, sadece yeni kopyayı (itemModel) oluşturuyoruz
                GameObject itemModel = Instantiate(modelPrefab, 
                    new Vector3(0.2f, 0.1f, 0.8f), 
                    Quaternion.Euler(7.7f, -5f, -20f));

                // Görsel hataları önlemek için: Önce kopyayı kapat
                itemModel.SetActive(false);

                // Modeli el tutucuya (toolHolder) bağla
                itemModel.transform.SetParent(toolHolder.transform, false);
                
                // Now correctly positioned and parented, we can enable it
                itemModel.SetActive(true);
            }
            else
            {
                Debug.LogWarning($"[EquipSystem] Model prefab not found: {selectedItemName} (_Model, Model, veya bare)");
            }
        }
    }

    GameObject GetSelectedItem(int slotNumber)
    {
        // Safe check for index
        if (slotNumber <= 0 || slotNumber > quickSlotsList.Count) return null;

        Transform slotTransform = quickSlotsList[slotNumber - 1].transform;
        
        foreach (Transform child in slotTransform)
        {
            if (child.GetComponent<InventoryItem>() != null)
            {
                return child.gameObject;
            }
        }
        return null; // Return null if no item found
    }

    bool checkIfSlotIsFull(int slotNumber)
    {
         if (slotNumber > 0 && slotNumber <= quickSlotsList.Count)
        {
            foreach (Transform child in quickSlotsList[slotNumber - 1].transform)
            {
                if (child.GetComponent<InventoryItem>() != null)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void PopulateSlotList()
    {
        quickSlotsList.Clear();

        foreach (Transform child in quickSlotsPanel.transform)
        {
            // Add if it has the tag OR if it's named "QuickSlot"
            if (child.CompareTag("QuickSlot") || child.name.Contains("QuickSlot"))
            {
                quickSlotsList.Add(child.gameObject);
                // Debug.Log("EquipSystem: Added slot " + child.name);
            }
        }

        // If still empty, add ALL direct children as a fallback
        if (quickSlotsList.Count == 0)
        {
            foreach (Transform child in quickSlotsPanel.transform)
            {
                quickSlotsList.Add(child.gameObject);
                // Debug.Log("EquipSystem Fallback: Added slot " + child.name);
            }
        }
    }

    public void AddToQuickSlots(GameObject itemToEquip)
    {
        // Find next free slot
        GameObject availableSlot = FindNextEmptySlot();

        if (availableSlot != null)
        {
            // Set transform of our object
            itemToEquip.transform.SetParent(availableSlot.transform, false);
            // reset position and scale
            itemToEquip.transform.localPosition = Vector3.zero;
            itemToEquip.transform.localScale = Vector3.one;

            // Getting clean name
            string cleanName = itemToEquip.name.Replace("(Clone)", "");
            // Adding item to list
            itemList.Add(cleanName);

            InventorySystem.Instance.ReCalculateList();
        }
    }


    public GameObject FindNextEmptySlot()
    {
        foreach (GameObject slot in quickSlotsList)
        {
            // Check if any child has InventoryItem component
            bool hasItem = false;
            foreach (Transform child in slot.transform)
            {
                if (child.GetComponent<InventoryItem>() != null)
                {
                    hasItem = true;
                    break;
                }
            }

            if (!hasItem)
            {
                return slot;
            }
        }
        return null;
    }

    public bool CheckIfFull()
    {
        int counter = 0;

        foreach (GameObject slot in quickSlotsList)
        {
            foreach (Transform child in slot.transform)
            {
                if (child.GetComponent<InventoryItem>() != null)
                {
                    counter += 1;
                    break;
                }
            }
        }

        if (counter == 7)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private string CalculatedItemModel(string selectedItem)
    {
        switch (selectedItem)
        {
            case "Bow":
                return "Bow_Model";
            default:
                return null;
        }
    }
}
