using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectionManager : MonoBehaviour
{
    public GameObject interaction_Info_UI;
    public static SelectionManager Instance { get; set; }
    public bool onTarget;
    TextMeshProUGUI interaction_text;

    public Image centerDotImage;
    public Image HandIcon;

    public bool handIsVisible;

    public GameObject selectedTree;
    public GameObject chopHolder;

    public GameObject selectedStorageBox;

    public GameObject selectedObject;
    public LayerMask interactableLayer;

    public GameObject selectedCampfire;
    public GameObject selectedBed;
    public GameObject selectedDoor;



    private void Start()
    {
        onTarget = false;
        interaction_text = interaction_Info_UI.GetComponentInChildren<TextMeshProUGUI>();
    }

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

    void Update()
    {
        if (Camera.main == null)
        {
            return;
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        // 1. IF WE COLLIDE WITH SOMETHING
        if (Physics.Raycast(ray, out hit, 4f, interactableLayer))
        {
            var r_animal = hit.transform.GetComponentInParent<Animal>();
            if (r_animal != null)
                 Debug.Log($"[SelectDebug] Hit: {hit.transform.name}. Found Animal: {r_animal.animalName}. InRange: {r_animal.playerInRange}. Dead: {r_animal.isDead}");

            InteractableObject interactable = hit.transform.GetComponentInParent<InteractableObject>();
            Animal animal = hit.transform.GetComponent<Animal>();
            ChoppableTree hitTree = hit.transform.GetComponentInParent<ChoppableTree>();
            // ChoppableTree may be on a child object (like TreeBase), check it as well
            if (hitTree == null) hitTree = hit.transform.GetComponentInChildren<ChoppableTree>();

            Debug.Log($"[StorageDebug] Raw Hit: {hit.transform.name}");
            StorageBox storageBox = hit.transform.GetComponentInParent<StorageBox>();
            if (storageBox != null)
            {
                 Debug.Log($"[StorageDebug] Script Found on: {storageBox.name} | Range: {storageBox.playerInRange} | PlacementMode: {PlacementSystem.Instance.inPlacementMode}");
            }

            if (storageBox && storageBox.playerInRange && PlacementSystem.Instance.inPlacementMode == false)
            {
                interaction_text.text = "Open";
                interaction_Info_UI.SetActive(true);

                selectedStorageBox = storageBox.gameObject;

                if (Input.GetMouseButtonDown(0))
                {
                    StorageManager.Instance.OpenBox(storageBox);
                }

            }
            else
            {
                if (selectedStorageBox != null)
                {
                    selectedStorageBox = null;
                }
            }



            Campfire campfire= hit.transform.GetComponentInParent<Campfire>();
            if (campfire != null)
            {
                Debug.Log($"[CampfireDebug] Script Found on: {campfire.name} | Range: {campfire.playerInRange} | PlacementMode: {PlacementSystem.Instance.inPlacementMode}");
            }

            if (campfire && campfire.playerInRange && PlacementSystem.Instance.inPlacementMode == false)
            {
                interaction_text.text = "Interact";
                interaction_Info_UI.SetActive(true);

                selectedCampfire = campfire.gameObject;

                if (Input.GetMouseButtonDown(0) && campfire.isCooking == false)
                {
                    campfire.OpenUI();
                }

            }
            else
            {
                if (selectedCampfire != null)
                {
                    selectedCampfire = null;
                }
            }


            Bed bed = hit.transform.GetComponentInParent<Bed>();
            if (bed != null)
            {
                Debug.Log($"[BedDebug] Script Found on: {bed.name} | Range: {bed.playerInRange} | PlacementMode: {PlacementSystem.Instance.inPlacementMode}");
            }

            if (bed && bed.playerInRange && PlacementSystem.Instance.inPlacementMode == false)
            {
                interaction_text.text = "Sleep (Press E to Sleep)";
                interaction_Info_UI.SetActive(true);

                selectedBed = bed.gameObject;

                if (Input.GetMouseButtonDown(0))
                {
                    selectedBed.GetComponent<Bed>().TrySleep();
                }

            }
            else
            {
                if (selectedBed != null)
                {
                    selectedBed = null;
                }
            }





            TriggerDoor door = hit.transform.GetComponentInParent<TriggerDoor>();
            if (door != null)
            {
                Debug.Log($"[DoorDebug] Script Found on: {door.name} | Range: {door.playerInRange} | HitObj: {hit.transform.name}");
            }
            else
            {
                // Script bulunamadiysa, belki child'lardadir? (Nadiren gerekebilir ama kontrol edelim)
                 TriggerDoor childDoor = hit.transform.GetComponentInChildren<TriggerDoor>();
                 if(childDoor != null) {
                     Debug.Log($"[DoorDebug] TriggerDoor found in CHILDREN of {hit.transform.name} on obj: {childDoor.name}. Use GetComponentInParent logic carefully.");
                     // If inside child and searching for parent, adjust logic accordingly.
                     door = childDoor; 
                 } else {
                     Debug.Log($"[DoorDebug] Ray hit {hit.transform.name} but NO TriggerDoor script found on it or its parents.");
                 }
            }

            // PlacementSystem varsa modunu kontrol et, yoksa false varsay
            bool isPlacementMode = (PlacementSystem.Instance != null && PlacementSystem.Instance.inPlacementMode);

            if (door && door.playerInRange && isPlacementMode == false)
            {
                interaction_text.text = door.isDoorOpen ? "Close ( Press E )" : "Open ( Press E )";
                interaction_Info_UI.SetActive(true);

                selectedDoor = door.gameObject;

                // Open/close with the E key based on player input
                if (Input.GetKeyDown(KeyCode.E))
                {
                    Debug.Log("[SelectionManager] 'E' key detected on Door. Calling ToggleDoor()...");
                    door.ToggleDoor();
                }

            }
            else
            {
                if (selectedDoor != null)
                {
                    selectedDoor = null;
                }
            }


            // --- HAYVAN KONTROLÜ ---
            bool isAnimal = (animal != null);
            if (isAnimal && animal.playerInRange) 
            {
                if (animal.isDead)
                {
                    interaction_text.text = "Loot";
                    interaction_Info_UI.SetActive(true);
                    centerDotImage.gameObject.SetActive(false);
                    HandIcon.gameObject.SetActive(true);
                    handIsVisible = true;

                    if (Input.GetMouseButtonDown(0))
                    {
                        Lootable lootable = animal.GetComponent<Lootable>();
                        Loot(lootable);
                    }
                }
                else
                {
                    interaction_text.text = animal.animalName;
                    interaction_Info_UI.SetActive(true);
                    centerDotImage.gameObject.SetActive(true);
                    HandIcon.gameObject.SetActive(false);

                    if (Input.GetMouseButtonDown(0) && EquipSystem.Instance.IsHoldingWeapon())
                    {
                        StartCoroutine(DealDamageTo(animal, 0.3f, (int)EquipSystem.Instance.GetWeaponDamage()));
                    }
                }
            }

            // --- AĞAÇ KONTROLÜ ---
            if (hitTree != null)
            {
                if (!hitTree.enabled) hitTree.enabled = true; // Ensure script is enabled so Coroutines run
                hitTree.canBeChopped = true;
                selectedTree = hitTree.gameObject;
                chopHolder.gameObject.SetActive(true);

                if (Input.GetMouseButtonDown(0))
                {
                    hitTree.GetHit();
                }
            }
            else
            {
                ClearTreeSelection();
            }

            // --- ETKİLEŞİMLİ OBJE (STICK VB.) KONTROLÜ ---
            // Interact only if it is not an animal and not a ChoppableTree
            // hitTree is already defined on line 70, reuse it
            if (interactable != null && !isAnimal && hitTree == null)
            {
                // Eğer ağaca bakıyorsak etkileşim yazısını kapat (çakışmasınlar diye senin mantığın)
                if (selectedTree != null)
                {
                    HideInteractionUI();
                }
                else
                {
                    onTarget = true;
                    selectedObject = interactable.gameObject;

                    interaction_text.text = interactable.GetItemName();
                    interaction_Info_UI.SetActive(true);

                    if (interactable.CompareTag("pickable"))
                    {
                        centerDotImage.gameObject.SetActive(false);
                        HandIcon.gameObject.SetActive(true);
                        handIsVisible = true;

                        if (Input.GetMouseButtonDown(0))
                        {

                            interactable.PickupItem();
                        }
                    }
                    else
                    {
                        centerDotImage.gameObject.SetActive(true);
                        HandIcon.gameObject.SetActive(false);
                        handIsVisible = false;

                        if (Input.GetMouseButtonDown(0))
                        {

                            interactable.PickupItem();
                        }
                    }
                }
            }
            else if (!animal && selectedStorageBox == null && selectedCampfire == null && selectedBed == null && selectedDoor == null) // If neither interactable nor animal
            {
                HideInteractionUI();
            }
        }
        // 2. EĞER HİÇBİR ŞEYE ÇARPMIYORSAK (BOŞLUĞA BAKIYORSAK)
        else
        {
            HideInteractionUI();
            ClearTreeSelection();
        }
    }

    // Helper Function: Hides texts and icons
    private void HideInteractionUI()
    {
        onTarget = false;
        selectedObject = null;
        interaction_Info_UI.SetActive(false);
        centerDotImage.gameObject.SetActive(true);
        HandIcon.gameObject.SetActive(false);
        handIsVisible = false;
    }

    // Yardımcı Fonksiyon: Ağaç seçimini temizler
    private void ClearTreeSelection()
    {
        if (selectedTree != null)
        {
            var currentTree = selectedTree.GetComponent<ChoppableTree>();
            if (currentTree) currentTree.canBeChopped = false;
            selectedTree = null;
        }
        chopHolder.gameObject.SetActive(false);
    }

    public void DisableSelection()
    {
        HandIcon.enabled = false;
        centerDotImage.enabled = false;
        interaction_Info_UI.SetActive(false);
        selectedObject = null;
    }

    public void EnableSelection()
    {
        HandIcon.enabled = true;
        centerDotImage.enabled = true;
        interaction_Info_UI.SetActive(true);
    }

    private void Loot(Lootable lootable)
    {
        if (lootable.wasLootCalculated == false)
        {
            List<LootRecieved> recievedLoot = new List<LootRecieved>();

            foreach (LootPossibility loot in lootable.possibleLoot)
            {
                var lootAmount = UnityEngine.Random.Range(loot.amountMin, loot.amountMax + 1);
                if (lootAmount != 0)
                {
                    LootRecieved It = new LootRecieved();
                    It.item = loot.item;
                    It.amount = lootAmount;
                    recievedLoot.Add(It);
                }
            }

            lootable.finalLoot = recievedLoot;
            lootable.wasLootCalculated = true;
        }

        foreach (LootRecieved lootRecieved in lootable.finalLoot)
        {
            for (int i = 0; i < lootRecieved.amount; i++)
            {
                // Resources klasöründe item isminde prefab olduğundan emin ol
                // Loot spawn pozisyonunu biraz yukarı alıp randomize et
                Vector3 spawnPos = lootable.gameObject.transform.position + Vector3.up * 1.5f;
                spawnPos += new Vector3(UnityEngine.Random.Range(-0.2f, 0.2f), 0, UnityEngine.Random.Range(-0.2f, 0.2f));
                
                GameObject lootSpawn = Instantiate(lootRecieved.item, spawnPos, Quaternion.identity);

                // --- FİZİK DÜZELTMESİ ---
                // Oluşan objenin yere düşmesini garantile
                Rigidbody rb = lootSpawn.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.useGravity = true;
                    // Apply a slight force for a natural fall
                    rb.AddForce(new Vector3(UnityEngine.Random.Range(-1f, 1f), 1f, UnityEngine.Random.Range(-1f, 1f)), ForceMode.Impulse);
                }
                else
                {
                    // Add Rigidbody if missing (safety fallback)
                    rb = lootSpawn.AddComponent<Rigidbody>();
                    rb.isKinematic = false;
                    rb.useGravity = true;
                }
            }
        }
        
        // Loot toplandıktan sonra UI'ı hemen temizle
        HideInteractionUI();

        // Blood cleanup
        Animal animal = lootable.GetComponent<Animal>();
        if(animal)
        {
             Debug.Log($"[LootDebug] Found Animal on lootable. Blood object: {animal.blood}");
             if (animal.blood != null)
             {
                Destroy(animal.blood);
                Debug.Log($"[LootDebug] Destroyed blood object.");
             }
        }
        else
        {
             Debug.Log($"[LootDebug] Could NOT find Animal component on lootable: {lootable.name}");
        }

        Destroy(lootable.gameObject);
    }

    IEnumerator DealDamageTo(Animal animal, float delay, int damage)
    {
        yield return new WaitForSeconds(delay);
        if(animal != null) animal.TakeDamage(damage);
    }
}