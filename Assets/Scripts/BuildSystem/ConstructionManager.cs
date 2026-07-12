using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConstructionManager : MonoBehaviour
{
    public static ConstructionManager Instance { get; set; }

    public GameObject itemToBeConstructed;
    public bool inConstructionMode = false;
    public GameObject constructionHoldingSpot;

    public bool isValidPlacement;

    public bool selectingAGhost;
    public GameObject selectedGhost;
    public GameObject constructionUI;

    public GameObject player;

    public Material ghostSelectedMat;
    public Material ghostSemiTransparentMat;
    public Material ghostFullTransparentMat;

    public Vector3 doorOffset;
    public Vector3 doorRotationOffset;
    public List<GameObject> allGhostsInExistence = new List<GameObject>();
    public GameObject itemToBeDestroyed;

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

    public void ActivateConstructionPlacement(string itemToConstruct)
    {
        GameObject item = Instantiate(Resources.Load<GameObject>(itemToConstruct));
        item.name = itemToConstruct;
        item.transform.SetParent(constructionHoldingSpot.transform, false);
        itemToBeConstructed = item;
        itemToBeConstructed.GetComponent<Constructable>().isActive = true;
        itemToBeConstructed.GetComponent<Constructable>().solidCollider.enabled = false;
        inConstructionMode = true;
    }

    private void GetAllGhosts(GameObject itemToBeConstructed)
    {
        List<GameObject> ghostlist = itemToBeConstructed.gameObject.GetComponent<Constructable>().ghostList;
        foreach (GameObject ghost in ghostlist)
        {
            allGhostsInExistence.Add(ghost);
        }
    }
    private void PerformGhostDeletionScan()
    {
        // Adım 1: Önce listedeki silinmiş (null) objeleri temizle
        allGhostsInExistence.RemoveAll(ghost => ghost == null);

        // Adım 2: Aynı pozisyonda olanları işaretle
        foreach (GameObject ghost in allGhostsInExistence)
        {
            // TryGetComponent kullanarak scriptin varlığını güvenli kontrol et
            if (ghost != null && ghost.TryGetComponent<GhostItem>(out GhostItem ghostScript))
            {
                if (ghostScript.hasSamePosition == false)
                {
                    foreach (GameObject ghostX in allGhostsInExistence)
                    {
                        if (ghostX != null && ghost != ghostX && ghostX.TryGetComponent<GhostItem>(out GhostItem ghostXScript))
                        {
                            if (XPositionToAccurateFloat(ghost) == XPositionToAccurateFloat(ghostX) &&
                                ZPositionToAccurateFloat(ghost) == ZPositionToAccurateFloat(ghostX))
                            {
                                ghostXScript.hasSamePosition = true;
                            }
                        }
                    }
                }
            }
        }

        // Step 3: Delete marked items and remove from list
        for (int i = allGhostsInExistence.Count - 1; i >= 0; i--)
        {
            GameObject ghostObj = allGhostsInExistence[i];
            if (ghostObj != null && ghostObj.GetComponent<GhostItem>().hasSamePosition)
            {
                allGhostsInExistence.RemoveAt(i);
                DestroyImmediate(ghostObj);
            }
        }
    }

    private float XPositionToAccurateFloat(GameObject ghost)
    {
        if (ghost != null)
        {
            float pos = ghost.gameObject.transform.position.x;
            return Mathf.Round(pos * 100f) / 100f;
        }
        return 0;
    }

    private float ZPositionToAccurateFloat(GameObject ghost)
    {
        if (ghost != null)
        {
            float pos = ghost.gameObject.transform.position.z;
            return Mathf.Round(pos * 100f) / 100f;
        }
        return 0;
    }

    private void Update()
    {
        constructionUI.SetActive(inConstructionMode);

        if (itemToBeConstructed != null && inConstructionMode)
        {
            // Free placement color for foundations
            if (itemToBeConstructed.name == "FoundationModel")
            {
                isValidPlacement = CheckValidConstructionPosition();
                if (isValidPlacement) itemToBeConstructed.GetComponent<Constructable>().SetValidColor();
                else itemToBeConstructed.GetComponent<Constructable>().SetInvalidColor();
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                var selectionTransform = hit.transform;
                // DEBUG: Neye çarptığını konsolda gör
                Debug.Log("Çarpılan Obje: " + selectionTransform.name + " Tag: " + selectionTransform.tag);

                // 1. TEMEL HAYALETİ
                if (selectionTransform.gameObject.CompareTag("ghost") && itemToBeConstructed.name == "FoundationModel")
                {
                    LockToGhost(selectionTransform.gameObject);
                }
                // 2. DUVAR/KAPI HAYALETİ
                else if (selectionTransform.gameObject.CompareTag("wallGhost") && (itemToBeConstructed.name == "WallModel" || itemToBeConstructed.name == "DoorModel"))
                {
                    LockToGhost(selectionTransform.gameObject);
                }
                // 3. TAVAN HAYALETİ
                else if (selectionTransform.gameObject.CompareTag("ceilingGhost") && itemToBeConstructed.name == "CeilingModel")
                {
                    LockToGhost(selectionTransform.gameObject);
                }
                else
                {
                    itemToBeConstructed.SetActive(true);
                    selectedGhost = null;
                    selectingAGhost = false;
                }
            }
        }

        if (Input.GetMouseButtonDown(0) && inConstructionMode)
        {
            if (isValidPlacement && !selectingAGhost && itemToBeConstructed.name == "FoundationModel")
            {
                PlaceItemFreeStyle();
                DestroyItem(itemToBeDestroyed);
            }
            else if (selectingAGhost)
            {
                PlaceItemInGhostPosition(selectedGhost);
                DestroyItem(itemToBeDestroyed);
            }
        }

        if (Input.GetKeyDown(KeyCode.X) && inConstructionMode)
        {
            if (itemToBeDestroyed != null) itemToBeDestroyed.SetActive(true);
            itemToBeDestroyed = null;
            // DÜZELTME: İptal ederken stack düşmemeli, direkt objeyi yok etmeliyiz
            DestroyImmediate(itemToBeConstructed);
            itemToBeConstructed = null;
            inConstructionMode = false;
        }
    }

    private void LockToGhost(GameObject ghost)
    {
        itemToBeConstructed.SetActive(false);
        selectingAGhost = true;
        selectedGhost = ghost;
        isValidPlacement = true; // Hayalete kilitlendiğinde her zaman geçerli say
    }

    private void PlaceItemInGhostPosition(GameObject copyOfGhost)
    {
        Vector3 ghostPosition = copyOfGhost.transform.position;
        Quaternion ghostRotation = copyOfGhost.transform.rotation;

        selectedGhost.gameObject.SetActive(false);
        itemToBeConstructed.gameObject.SetActive(true);

        itemToBeConstructed.transform.SetParent(EnvironmentManager.Instance.placeables.transform, true);

        // IMPORTANT: Align first to the ghost's exact position and rotation
        itemToBeConstructed.transform.position = ghostPosition;
        itemToBeConstructed.transform.rotation = ghostRotation;

        // KAPI DÜZELTMESİ: İsim kontrolünü daha güvenli hale getirdik
        if (itemToBeConstructed.name.Contains("DoorModel"))
        {
            // Kapı modelinin pivotuna göre ince ayar (ÖNCE POZİSYON)
            itemToBeConstructed.transform.position += itemToBeConstructed.transform.right * doorOffset.x;
            itemToBeConstructed.transform.position += itemToBeConstructed.transform.up * doorOffset.y;
            itemToBeConstructed.transform.position += itemToBeConstructed.transform.forward * doorOffset.z;

            // ROTASYON AYARI (İnce ayar)
            itemToBeConstructed.transform.Rotate(doorRotationOffset);

            // ÖNEMLİ: Hierarchy değişikliğini POZİSYONDAN SONRA yap
            // Böylece ghost'lar doğru konuma taşındıktan sonra ayrılır
            // FIXED: Don't extract members for DoorModel logic to preserve hierarchy
            // itemToBeConstructed.GetComponent<Constructable>().ExtractGhostMembers();

            // Kapı yerleşince tag ayarla
            itemToBeConstructed.tag = "placedDoor";

            DestroyItem(selectedGhost); // Hayaleti sil
        }
        else if (itemToBeConstructed.name.Contains("WallModel"))
        {
            itemToBeConstructed.GetComponent<Constructable>().ExtractGhostMembers();
            itemToBeConstructed.tag = "placedWall";
            DestroyItem(selectedGhost);
        }
        else if (itemToBeConstructed.name.Contains("FoundationModel"))
        {
            itemToBeConstructed.GetComponent<Constructable>().ExtractGhostMembers();
            itemToBeConstructed.tag = "placedFoundation";
            GetAllGhosts(itemToBeConstructed);
            PerformGhostDeletionScan();
        }
        else if (itemToBeConstructed.name.Contains("CeilingModel"))
        {
            itemToBeConstructed.GetComponent<Constructable>().ExtractGhostMembers();
            itemToBeConstructed.tag = "placedCeiling";
            GetAllGhosts(itemToBeConstructed);
            PerformGhostDeletionScan();
            DestroyItem(selectedGhost);
        }

        // Ortak ayarlar
        itemToBeConstructed.GetComponent<Constructable>().solidCollider.enabled = true;
        itemToBeConstructed.GetComponent<Constructable>().SetDefaultColor();

        itemToBeConstructed = null;
        inConstructionMode = false;
    }

    private void PlaceItemFreeStyle()
    {
        itemToBeConstructed.transform.SetParent(EnvironmentManager.Instance.placeables.transform, true);
        itemToBeConstructed.GetComponent<Constructable>().ExtractGhostMembers();
        itemToBeConstructed.GetComponent<Constructable>().SetDefaultColor();
        itemToBeConstructed.GetComponent<Constructable>().isActive = false;
        itemToBeConstructed.GetComponent<Constructable>().enabled = false;
        itemToBeConstructed.GetComponent<Constructable>().solidCollider.enabled = true;

        GetAllGhosts(itemToBeConstructed);
        PerformGhostDeletionScan();

        itemToBeConstructed = null;
        inConstructionMode = false;
    }

    void DestroyItem(GameObject item)
    {
        if (item == null) return;
        InventoryItem inventoryItem = item.GetComponent<InventoryItem>();
        if (inventoryItem != null)
        {
            InventorySlot slot = inventoryItem.GetComponentInParent<InventorySlot>();
            inventoryItem.amountInInventory--;
            if (inventoryItem.amountInInventory <= 0)
            {
                if (slot != null) slot.itemInSlot = null;
                DestroyImmediate(item);
            }
            else
            {
                item.SetActive(true);
                if (slot != null) slot.UpdateItemInSlot();
            }
        }
        else DestroyImmediate(item);

        InventorySystem.Instance.ReCalculateList();
        CraftingSystem.Instance.RefreshNeededItems();
    }

    private bool CheckValidConstructionPosition()
    {
        if (itemToBeConstructed != null) return itemToBeConstructed.GetComponent<Constructable>().isValidToBeBuilt;
        return false;
    }
}