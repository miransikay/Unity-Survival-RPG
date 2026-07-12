using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingSystem : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject craftingScreenUI;
    public GameObject toolsScreenUI, survivalScreenUI,constructionScreenUI;

    public List<string> inventoryItemList = new List<string>();

    private Button toolsBTN,survivalBTN,constructionBTN;
    private Button craftAxeBTN, craftPlankBTN, craftFoundationBTN, craftWallBTN, craftStorageBoxBTN, craftCampfireBTN, craftBedBTN, craftCeilingBTN , craftDoorBTN;
    public TextMeshProUGUI AxeReq1, AxeReq2, PlankReq1, FoundationReq1, WallReq1, StorageBoxReq1, CampfireReq1, CampfireReq2,  BedReq1, BedReq2, CeilingReq1, DoorReq1;

    public bool isOpen;

    // Blueprint tanımlaması (Eğer Blueprint sınıfında değişken isimleri farklıysa burayı kontrol etmelisin)
    public Blueprint AxeBLP = new Blueprint("Axe",1, 2, "Stone", 3, "Stick", 3);
    public Blueprint PlankBLP = new Blueprint("Plank",2, 1, "Log", 1, "", 0);
    public Blueprint FoundationBLP = new Blueprint("Foundation", 1, 1, "Plank", 3, "", 0);
    public Blueprint WallBLP = new Blueprint("Wall", 1, 1, "Plank", 2, "", 0);
    public Blueprint StorageBoxBLP = new Blueprint("StorageBox", 1, 1, "Plank", 2, "", 0);
    public Blueprint CampfireBLP = new Blueprint("Campfire", 1, 2, "Stone", 3, "Stick", 3);
    public Blueprint BedBLP = new Blueprint("Bed", 1, 2, "Plank", 2, "Stick", 3);
    public Blueprint CeilingBLP = new Blueprint("Ceiling", 1, 1, "Plank", 2, "", 0);
    public Blueprint DoorBLP = new Blueprint("Door", 1, 1, "Plank", 2, "", 0);

    public static CraftingSystem Instance { get; set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        isOpen = false;

        // UI Button and Text Assignments
        toolsBTN = craftingScreenUI.transform.Find("ToolsButton").GetComponent<Button>();
        toolsBTN.onClick.AddListener(delegate { OpenToolsCategory(); });

        survivalBTN = craftingScreenUI.transform.Find("SurvivalButton").GetComponent<Button>();
        survivalBTN.onClick.AddListener(delegate { OpenSurvivalCategory(); });

        constructionBTN = craftingScreenUI.transform.Find("ConstructionButton").GetComponent<Button>();
        constructionBTN.onClick.AddListener(delegate { OpenConstructionCategory(); });



        //AXE
        AxeReq1 = toolsScreenUI.transform.Find("Axe").transform.Find("req1").GetComponent<TextMeshProUGUI>();
        AxeReq2 = toolsScreenUI.transform.Find("Axe").transform.Find("req2").GetComponent<TextMeshProUGUI>();

        craftAxeBTN = toolsScreenUI.transform.Find("Axe").transform.Find("Button").GetComponent<Button>();
        craftAxeBTN.onClick.AddListener(delegate { CraftAnyItem(AxeBLP); });

        //Plank
        PlankReq1 = constructionScreenUI.transform.Find("Plank").transform.Find("req1").GetComponent<TextMeshProUGUI>();
       

        craftPlankBTN = constructionScreenUI.transform.Find("Plank").transform.Find("Button").GetComponent<Button>();
        craftPlankBTN.onClick.AddListener(delegate { CraftAnyItem(PlankBLP); });

        //Foundation
        FoundationReq1 = constructionScreenUI.transform.Find("Foundation").transform.Find("req1").GetComponent<TextMeshProUGUI>();


        craftFoundationBTN = constructionScreenUI.transform.Find("Foundation").transform.Find("Button").GetComponent<Button>();
        craftFoundationBTN.onClick.AddListener(delegate { CraftAnyItem(FoundationBLP); });

        //Wall
        WallReq1 = constructionScreenUI.transform.Find("Wall").transform.Find("req1").GetComponent<TextMeshProUGUI>();


        craftWallBTN = constructionScreenUI.transform.Find("Wall").transform.Find("Button").GetComponent<Button>();
        craftWallBTN.onClick.AddListener(delegate { CraftAnyItem(WallBLP); });

        //StorageBox
        StorageBoxReq1 = survivalScreenUI.transform.Find("StorageBox").transform.Find("req1").GetComponent<TextMeshProUGUI>();


        craftStorageBoxBTN = survivalScreenUI.transform.Find("StorageBox").transform.Find("Button").GetComponent<Button>();
        craftStorageBoxBTN.onClick.AddListener(delegate { CraftAnyItem(StorageBoxBLP); });

        //Campfire
        CampfireReq1 = survivalScreenUI.transform.Find("Campfire").transform.Find("req1").GetComponent<TextMeshProUGUI>();
        CampfireReq2 = survivalScreenUI.transform.Find("Campfire").transform.Find("req2").GetComponent<TextMeshProUGUI>();


        craftCampfireBTN = survivalScreenUI.transform.Find("Campfire").transform.Find("Button").GetComponent<Button>();
        craftCampfireBTN.onClick.AddListener(delegate { CraftAnyItem(CampfireBLP); });

        //Bed
        BedReq1 = survivalScreenUI.transform.Find("Bed").transform.Find("req1").GetComponent<TextMeshProUGUI>();
        BedReq2 = survivalScreenUI.transform.Find("Bed").transform.Find("req2").GetComponent<TextMeshProUGUI>();


        craftBedBTN = survivalScreenUI.transform.Find("Bed").transform.Find("Button").GetComponent<Button>();
        craftBedBTN.onClick.AddListener(delegate { CraftAnyItem(BedBLP); });

        // Ceiling
        CeilingReq1 = constructionScreenUI.transform.Find("Ceiling").transform.Find("req1").GetComponent<TextMeshProUGUI>();


        craftCeilingBTN = constructionScreenUI.transform.Find("Ceiling").transform.Find("Button").GetComponent<Button>();
        craftCeilingBTN.onClick.AddListener(delegate { CraftAnyItem(CeilingBLP); });

        // Door
        DoorReq1 = constructionScreenUI.transform.Find("Door").transform.Find("req1").GetComponent<TextMeshProUGUI>();


        craftDoorBTN = constructionScreenUI.transform.Find("Door").transform.Find("Button").GetComponent<Button>();
        craftDoorBTN.onClick.AddListener(delegate { CraftAnyItem(DoorBLP); });


    }

    public void OpenToolsCategory()
    {
        craftingScreenUI.SetActive(false);
        toolsScreenUI.SetActive(true);
        survivalScreenUI.SetActive(false);
        constructionScreenUI.SetActive(false);
    }

    public void OpenSurvivalCategory()
    {
        craftingScreenUI.SetActive(false);
        toolsScreenUI.SetActive(false);
        survivalScreenUI.SetActive(true);
        constructionScreenUI.SetActive(false);

    }

    public void OpenConstructionCategory()
    {
        craftingScreenUI.SetActive(false);
        toolsScreenUI.SetActive(false);
        survivalScreenUI.SetActive(false);
        constructionScreenUI.SetActive(true);
    }

    // Kategori ekranlarından CraftingScreen'e geri dön
    public void BackToCraftingScreen()
    {
        toolsScreenUI.SetActive(false);
        survivalScreenUI.SetActive(false);
        constructionScreenUI.SetActive(false);
        craftingScreenUI.SetActive(true);
    }

    // CraftingScreen'i tamamen kapat
    public void CloseCraftingScreen()
    {
        craftingScreenUI.SetActive(false);
        toolsScreenUI.SetActive(false);
        survivalScreenUI.SetActive(false);
        constructionScreenUI.SetActive(false);

        if (!InventorySystem.Instance.isOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            SelectionManager.Instance.EnableSelection();
            SelectionManager.Instance.enabled = true;
        }
        isOpen = false;
    }

    void CraftAnyItem(Blueprint blueprintToCraft)
    {
        for (var i = 0; i < blueprintToCraft.numberOfItemsToProduce; i++)
        {
            InventorySystem.Instance.AddToInventory(blueprintToCraft.itemName, true);
        }

        // Safety check to prevent audio playing errors (avoids CS1061 error)
        if (SoundManager.Instance != null && SoundManager.Instance.craftingSound != null)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.craftingSound);
        }

        // HATA DÜZELTME (CS7036): Coroutine'e blueprint parametresini gönderiyoruz
        StartCoroutine(craftedDelayForSound(blueprintToCraft));

        // 1. ADIM: Malzemeleri envanterden sil
        if (blueprintToCraft.numOfRequirements == 1)
        {
            InventorySystem.Instance.RemoveItem(blueprintToCraft.Req1, blueprintToCraft.Req1amount);
        }
        else if (blueprintToCraft.numOfRequirements == 2)
        {
            InventorySystem.Instance.RemoveItem(blueprintToCraft.Req1, blueprintToCraft.Req1amount);
            InventorySystem.Instance.RemoveItem(blueprintToCraft.Req2, blueprintToCraft.Req2amount);
        }

        // STEP 3: Refresh the list and UI
        StartCoroutine(calculate());
    }

    public IEnumerator calculate()
    {
        yield return 0;
        InventorySystem.Instance.ReCalculateList();
        RefreshNeededItems();
    }
    

    IEnumerator craftedDelayForSound(Blueprint blueprintToCraft)
    {
        yield return new WaitForSeconds(1f);

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C) && !ConstructionManager.Instance.inConstructionMode)
        {
            if (!isOpen)
            {
                craftingScreenUI.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                
                SelectionManager.Instance.DisableSelection();
                SelectionManager.Instance.enabled = false;
                isOpen = true;

                RefreshNeededItems();
            }
            else
            {
                craftingScreenUI.SetActive(false);
                toolsScreenUI.SetActive(false);
                survivalScreenUI.SetActive(false);
                constructionScreenUI.SetActive(false);

                if (!InventorySystem.Instance.isOpen)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;

                    SelectionManager.Instance.EnableSelection();
                    SelectionManager.Instance.enabled = true;
                }
                isOpen = false;

               
            }
        }
    }

    public void RefreshNeededItems()
    {
        if (InventorySystem.Instance == null) return;

        inventoryItemList = InventorySystem.Instance.itemList;

        int stone_count = 0;
        int stick_count = 0;
        int log_count = 0;
        int plank_count = 0;

        foreach (string item in inventoryItemList)
        {
            if (item.Trim().ToLower().Contains("stone")) stone_count++;
            if (item.Trim().ToLower().Contains("stick")) stick_count++;
            if (item.Trim().ToLower().Contains("log")) log_count++;
            if (item.Trim().ToLower().Contains("plank")) plank_count++;
        }


        //AXE
        if (AxeReq1 != null) AxeReq1.text = "3 Stone [" + stone_count + "]";
        if (AxeReq2 != null) AxeReq2.text = "3 Stick [" + stick_count + "]";

        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftAxeBTN != null)
        {
            craftAxeBTN.gameObject.SetActive(stone_count >= 3 && stick_count >= 3 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }

        //plank

        if (PlankReq1 != null) PlankReq1.text = "1 Log [" + log_count + "]";
       

        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftPlankBTN != null)
        {
            craftPlankBTN.gameObject.SetActive(log_count >= 1 && InventorySystem.Instance.CheckSlotsAvailable(2));
        }
        
        //Foundation

        if (FoundationReq1 != null) FoundationReq1.text = "3 Plank [" + plank_count + "]";


        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftFoundationBTN != null)
        {
            craftFoundationBTN.gameObject.SetActive(plank_count >= 3 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }
        
        
        //Wall

        if (WallReq1 != null) WallReq1.text = "2 Plank [" + plank_count + "]";


        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftWallBTN != null)
        {
            craftWallBTN.gameObject.SetActive(plank_count >= 2 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }

        //StorageBox

        if (StorageBoxReq1 != null) StorageBoxReq1.text = "2 Plank [" + plank_count + "]";


        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftStorageBoxBTN != null)
        {
            craftStorageBoxBTN.gameObject.SetActive(plank_count >= 2 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }


        //Campfire
        if (CampfireReq1 != null) CampfireReq1.text = "3 Stone [" + stone_count + "]";
        if (CampfireReq2 != null) CampfireReq2.text = "3 Stick [" + stick_count + "]";

        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftCampfireBTN != null)
        {
            craftCampfireBTN.gameObject.SetActive(stone_count >= 3 && stick_count >= 3 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }

        //Bed
        if (BedReq1 != null) BedReq1.text = "2 Plank [" + plank_count + "]";
        if (BedReq2 != null) BedReq2.text = "3 Stick [" + stick_count + "]";

        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftBedBTN != null)
        {
            craftBedBTN.gameObject.SetActive(plank_count >= 2 && stick_count >= 3 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }

        //Ceiling

        if (CeilingReq1 != null) CeilingReq1.text = "2 Plank [" + plank_count + "]";


        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftCeilingBTN != null)
        {
            craftCeilingBTN.gameObject.SetActive(plank_count >= 2 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }

        //Ceiling

        if (DoorReq1 != null) DoorReq1.text = "2 Plank [" + plank_count + "]";


        // Üretim butonu sadece yeterli malzeme varsa aktif olur
        if (craftDoorBTN != null)
        {
            craftDoorBTN.gameObject.SetActive(plank_count >= 2 && InventorySystem.Instance.CheckSlotsAvailable(1));
        }
    }
}