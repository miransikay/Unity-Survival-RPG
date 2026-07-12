using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StorageManager : MonoBehaviour
{
    public static StorageManager Instance { get; set; }

    [SerializeField] GameObject storageBoxSmallUI;
    [SerializeField] StorageBox selectedStorage;
    public bool storageUIOpen;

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

    public void OpenBox(StorageBox storage)
    {
        Debug.Log("StorageManager: OpenBox called.");
        SetSelectedStorage(storage);

        GameObject ui = GetRelevantUI(selectedStorage);
        if (ui == null)
        {
            Debug.LogError("StorageManager: GetRelevantUI returned NULL! Check if 'storageBoxSmallUI' is assigned in the Inspector.");
            return;
        }

        Debug.Log("StorageManager: Populating UI...");
        PopulateStorage(ui);

        GetRelevantUI(selectedStorage).SetActive(true);
        storageUIOpen = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SelectionManager.Instance.DisableSelection();
        SelectionManager.Instance.GetComponent<SelectionManager>().enabled = false;
    }

    private void PopulateStorage(GameObject storageUI)
    {
        // Get all slots of the ui
        List<GameObject> uiSlots = new List<GameObject>();

        foreach (Transform child in storageUI.transform)
        {
            uiSlots.Add(child.gameObject);
        }

        // Now, instantiate the prefab and set it as a child of each GameObject
        foreach (string name in selectedStorage.items)
        {
            foreach (GameObject slot in uiSlots)
            {
                if (slot.transform.childCount < 1)
                {
                    var loadedPrefab = Resources.Load<GameObject>(name);
                    if (loadedPrefab == null)
                    {
                        Debug.LogWarning($"[StorageManager] Resources'ta '{name}' bulunamadı. Atlaniyor.");
                        break;
                    }
                    
                    var itemToAdd = Instantiate(loadedPrefab, slot.transform.position, slot.transform.rotation);

                    itemToAdd.name = name;

                    itemToAdd.transform.SetParent(slot.transform);
                    break;
                }
            }
        }
    }

    public void CloseBox()
    {
        if (selectedStorage == null) return;
        
        GameObject ui = GetRelevantUI(selectedStorage);
        if (ui == null) return;
        
        RecalculateStorage(ui);


        ui.SetActive(false);
        storageUIOpen = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SelectionManager.Instance.EnableSelection();
        SelectionManager.Instance.GetComponent<SelectionManager>().enabled = true;
    }

    private void RecalculateStorage(GameObject storageUI)
    {
        if (storageUI == null || selectedStorage == null) return;
        
        // GEt all slots of the ui
        List<GameObject> uiSlots = new List<GameObject>();
        foreach (Transform child in storageUI.transform)
        {
            uiSlots.Add(child.gameObject);
        }

        // Clear list of items
        selectedStorage.items.Clear();

        List<GameObject> toBeDeleted = new List<GameObject>();

        // Take the inventory items and convert them into strings
        foreach (GameObject slot in uiSlots)
        {
            if (slot.transform.childCount > 0)
            {
                // Remove "Clone" text
                string name = slot.transform.GetChild(0).name;
                string str2 = "(Clone)";
                string result = name.Replace(str2, "");

                selectedStorage.items.Add(result);
                toBeDeleted.Add(slot.transform.GetChild(0).gameObject);
            }
        }

        foreach (GameObject obj in toBeDeleted)
        {
            Destroy(obj);
        }
    }

    public void SetSelectedStorage(StorageBox storage)
    {
        selectedStorage = storage;
    }

    private GameObject GetRelevantUI(StorageBox storage)
    {
        // Create a switch for other types
        return storageBoxSmallUI;
    }
}