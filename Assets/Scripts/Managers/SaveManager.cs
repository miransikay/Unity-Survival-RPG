using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; set; }

    

    private void Awake()
    {
        Debug.Log("SaveManager Awake called");
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            Debug.Log("SaveManager Instance set");
        }

        DontDestroyOnLoad(gameObject);
    }

    //Json Project Save Path
    string jsonPathProject;
    //Json External/Real Save Path
    string jsonPathPersistant;
    // Binary Save Path
    string binaryPath;

    string fileName = "SaveGame";

    public bool isSavingJson;

    public bool isLoading;

    public Canvas loadingScreen;

    private void Start()
    {
        jsonPathProject = Application.dataPath + Path.AltDirectorySeparatorChar;
        jsonPathPersistant = Application.persistentDataPath + Path.AltDirectorySeparatorChar;

        binaryPath = Application.persistentDataPath + Path.AltDirectorySeparatorChar; 
    }

    #region || ----------- General Section --------- ||

    #region || ----------- Saving --------- ||

    public void SaveGame(int slotNumber)
    {
        Debug.Log("Attempting to Save Game...");
        
        if (PlayerState.Instance == null)
        {
            Debug.LogError("PlayerState.Instance is NULL! Cannot save game. Make sure PlayerState script is in the scene.");
            return;
        }

        AllGameData data = new AllGameData();

        data.playerData = GetPlayerData();

        data.environmentData = GetEnvironmentData();

        SavingTypeSwitch(data, slotNumber);
    }

    private EnvironmentData GetEnvironmentData()
    {
        List<string> itemsPickedup = InventorySystem.Instance.itemsPickedup;

        List<TreeData> treesToSave = new List<TreeData>();

        foreach (Transform tree in EnvironmentManager.Instance.allTrees.transform)
        {
            if (tree.CompareTag("Tree"))
            {
                var td = new TreeData();
                td.name = "15ChoppableTree"; // This needs to be same as prefab name
                td.position = new float[] { tree.position.x, tree.position.y, tree.position.z };
                td.rotation = new float[] { tree.eulerAngles.x, tree.eulerAngles.y, tree.eulerAngles.z };

                treesToSave.Add(td);
            }
            else
            {
                var td = new TreeData();
                td.name = "Stump"; // This needs to be same as prefab name
                td.position = new float[] { tree.position.x, tree.position.y, tree.position.z };
                td.rotation = new float[] { tree.eulerAngles.x, tree.eulerAngles.y, tree.eulerAngles.z };

                treesToSave.Add(td);
            }
        }
        // Get all animals;
        List<string> allAnimals = new List<string>();
        foreach (Transform animalType in EnvironmentManager.Instance.allAnimals.transform)
        {
            foreach (Transform animal in animalType.transform)
            {
                allAnimals.Add(animal.gameObject.name);
            }
        }

        // Get information about storage boxes in the scene
        List<StorageData> allStorage = new List<StorageData>();
        foreach (Transform placeable in EnvironmentManager.Instance.placeables.transform)
        {
            if (placeable.gameObject.GetComponent<StorageBox>())
            {
                var sd = new StorageData();
                sd.items = placeable.gameObject.GetComponent<StorageBox>().items;
                sd.position = new float[] { placeable.position.x, placeable.position.y, placeable.position.z };
                sd.rotation = new float[] { placeable.eulerAngles.x, placeable.eulerAngles.y, placeable.eulerAngles.z };

                allStorage.Add(sd);
            }
        }

        // Get all placed objects (Foundation, Wall, Bed, Campfire, etc.)
        List<PlacedObjectData> allPlacedObjects = new List<PlacedObjectData>();
        foreach (Transform placeable in EnvironmentManager.Instance.placeables.transform)
        {
            // Skip StorageBox as it's saved separately
            if (placeable.gameObject.GetComponent<StorageBox>()) continue;

            var pod = new PlacedObjectData();
            // Remove (Clone) from name
            string cleanName = placeable.gameObject.name.Replace("(Clone)", "").Trim();
            pod.prefabName = cleanName;
            pod.position = new float[] { placeable.position.x, placeable.position.y, placeable.position.z };
            pod.rotation = new float[] { placeable.eulerAngles.x, placeable.eulerAngles.y, placeable.eulerAngles.z };

            allPlacedObjects.Add(pod);
        }


        return new EnvironmentData(itemsPickedup, treesToSave, allAnimals, allStorage, allPlacedObjects);
    }

    private PlayerData GetPlayerData()
    {
        if (PlayerState.Instance.playerBody == null)
        {
             Debug.LogError("PlayerState.Instance.playerBody is NULL! Cannot save position.");
        }

        float[] playerStats = new float[3];
        playerStats[0] = PlayerState.Instance.currentHealth;
        playerStats[1] = PlayerState.Instance.currentCalories;
        playerStats[2] = PlayerState.Instance.currentHydraPercent;

        float[] playerPosAndRot = new float[6];
        if (PlayerState.Instance.playerBody != null)
        {
            playerPosAndRot[0] = PlayerState.Instance.playerBody.transform.position.x;
            playerPosAndRot[1] = PlayerState.Instance.playerBody.transform.position.y;
            playerPosAndRot[2] = PlayerState.Instance.playerBody.transform.position.z;

            playerPosAndRot[3] = PlayerState.Instance.playerBody.transform.rotation.x;
            playerPosAndRot[4] = PlayerState.Instance.playerBody.transform.rotation.y;
            playerPosAndRot[5] = PlayerState.Instance.playerBody.transform.rotation.z;

            
        }
        string[] inventory = InventorySystem.Instance.itemList.ToArray();
        string[] quickSlots = GetQuickSlotsContent();

        return new PlayerData(playerStats, playerPosAndRot, inventory, quickSlots);
    }

    private string[] GetQuickSlotsContent()
    {
        List<string> temp = new List<string>();

        foreach (GameObject slot in EquipSystem.Instance.quickSlotsList)
        {
            if (slot.transform.childCount != 0)
            {
                string name = slot.transform.GetChild(0).name;
                string str2 = "(Clone)";
                string cleanName = name.Replace(str2, "");
                temp.Add(cleanName);
            }
        }

        return temp.ToArray();
    }

    public void SavingTypeSwitch(AllGameData gameData, int slotNumber)
    {
        if (isSavingJson)
        {
            SaveGameDataToJsonFile(gameData, slotNumber);
        }
        else
        {
            SaveGameDataToBinaryFile(gameData, slotNumber);
        }
    }

    #endregion

    #region || ----------- Loading --------- ||

    public AllGameData LoadingTypeSwitch(int slotNumber)
    {
        if (isSavingJson)
        {
            AllGameData gameData = LoadGameDataFromJsonFile(slotNumber);
            return gameData;
        }
        else
        {
            AllGameData gameData = LoadGameDataFromBinaryFile(slotNumber);
            return gameData;
        }
    }

    public void LoadGame(int slotNumber)
    {
        // Player Data
        AllGameData data = LoadingTypeSwitch(slotNumber);
        if (data == null)
        {
            Debug.LogWarning("No Valid Save Data found. Starting fresh.");
            return;
        }
        
        if (data.playerData != null)
        {
             SetPlayerData(data.playerData);
        }

        // Enviroment Data

        SetEnvironmentData(LoadingTypeSwitch(slotNumber).environmentData);

        isLoading = false;

        DisableLoadingScreen();

    }

    private void SetEnvironmentData(EnvironmentData environmentData)
    {
        foreach (Transform itemType in EnvironmentManager.Instance.allItems.transform)
        {
            foreach (Transform item in itemType.transform)
            {
                if (environmentData.pickedupItems.Contains(item.name))
                {
                    Destroy(item.gameObject);
                }
            }
        }

        foreach (Transform itemType in EnvironmentManager.Instance.allStones.transform)
        {
            foreach (Transform item in itemType.transform)
            {
                if (environmentData.pickedupItems.Contains(item.name))
                {
                    Destroy(item.gameObject);
                }
            }
        }

        foreach (Transform itemType in EnvironmentManager.Instance.allSticks.transform)
        {
            foreach (Transform item in itemType.transform)
            {
                if (environmentData.pickedupItems.Contains(item.name))
                {
                    Destroy(item.gameObject);
                }
            }
        }

        InventorySystem.Instance.itemsPickedup = environmentData.pickedupItems;


        // --------- Trees --------- //

        // Remove all default trees
        foreach (Transform tree in EnvironmentManager.Instance.allTrees.transform)
        {
            Destroy(tree.gameObject);
        }

        // Add trees and stumps
        foreach (TreeData tree in environmentData.treeData)
        {
            string prefabName = tree.name;
            if (prefabName == "Tree_Parent") prefabName = "15ChoppableTree";
            if (prefabName == "Srump") prefabName = "Stump";

            var treePrefab = Instantiate(Resources.Load<GameObject>(prefabName),
                new Vector3(tree.position[0], tree.position[1], tree.position[2]),
                Quaternion.Euler(tree.rotation[0], tree.rotation[1], tree.rotation[2]));

            treePrefab.transform.SetParent(EnvironmentManager.Instance.allTrees.transform);
        }

        // destroy animals that sholud not wxist
        
        foreach (Transform animalType in EnvironmentManager.Instance.allAnimals.transform)
        {
            foreach (Transform animal in animalType.transform)
            {
                if (environmentData.animals.Contains(animal.gameObject.name) == false)
                {
                    Destroy(animal.gameObject);
                }
            }
        }

        // Add storage boxes
        foreach (StorageData storage in environmentData.storage)
        {
            var storageBoxPrefab = Instantiate(Resources.Load<GameObject>("StorageBoxModel"),
                new Vector3(storage.position[0], storage.position[1], storage.position[2]),
                Quaternion.Euler(storage.rotation[0], storage.rotation[1], storage.rotation[2]));

            storageBoxPrefab.GetComponent<StorageBox>().items = storage.items;

            storageBoxPrefab.transform.SetParent(EnvironmentManager.Instance.placeables.transform);
        }

        // Add placed objects (Foundation, Wall, Bed, Campfire, etc.)
        if (environmentData.placedObjects != null)
        {
            foreach (PlacedObjectData pod in environmentData.placedObjects)
            {
                var prefab = Resources.Load<GameObject>(pod.prefabName);
                if (prefab == null)
                {
                    // Try with Model suffix
                    prefab = Resources.Load<GameObject>(pod.prefabName + "Model");
                }
                
                if (prefab != null)
                {
                    var obj = Instantiate(prefab,
                        new Vector3(pod.position[0], pod.position[1], pod.position[2]),
                        Quaternion.Euler(pod.rotation[0], pod.rotation[1], pod.rotation[2]));
                    
                    obj.name = pod.prefabName;
                    obj.transform.SetParent(EnvironmentManager.Instance.placeables.transform);
                    
                    // Disable PlacebleItem component if exists (so it doesn't show placement colors)
                    var placeableItem = obj.GetComponent<PlacebleItem>();
                    if (placeableItem != null) placeableItem.enabled = false;
                }
                else
                {
                    Debug.LogWarning($"[SaveManager] Could not load prefab: {pod.prefabName}");
                }
            }
        }

    }


    private void SetPlayerData(PlayerData playerData)
    {
        if (PlayerState.Instance == null || PlayerState.Instance.playerBody == null)
        {
            Debug.LogWarning("PlayerState or PlayerBody is missing. Cannot set player data.");
            return;
        }

        // Setting Player Stats

        PlayerState.Instance.currentHealth = playerData.playerStats[0];
        PlayerState.Instance.currentCalories = playerData.playerStats[1];
        PlayerState.Instance.currentHydraPercent = playerData.playerStats[2];

        // Setting Player Position

        Vector3 loadedPosition;
        loadedPosition.x = playerData.playerPositionAndRotation[0];
        loadedPosition.y = playerData.playerPositionAndRotation[1];
        loadedPosition.z = playerData.playerPositionAndRotation[2];

        PlayerState.Instance.playerBody.transform.position = loadedPosition;

        // Setting Player Rotation

        Vector3 loadedRotation;
        loadedRotation.x = playerData.playerPositionAndRotation[3];
        loadedRotation.y = playerData.playerPositionAndRotation[4];
        loadedRotation.z = playerData.playerPositionAndRotation[5];

        PlayerState.Instance.playerBody.transform.rotation = Quaternion.Euler(loadedRotation);

        // Setting the inventory content

        foreach (string item in playerData.inventoryContent)
        {
            InventorySystem.Instance.AddToInventory(item, true);
        }

        // Setting the quick slots content
        foreach (string item in playerData.quickSlotsContent)
        {
            // Find next free quick slot
            GameObject availableSlot = EquipSystem.Instance.FindNextEmptySlot();

            var itemToAdd = Instantiate(Resources.Load<GameObject>(item));

            itemToAdd.transform.SetParent(availableSlot.transform, false);
        }

       
    }

    public void StartLoadedGame(int slotNumber)
    {
        ActivateLoadingScreen();
        isLoading = true;

        SceneManager.LoadScene("SampleScene");

        StartCoroutine(DelayedLoading(slotNumber));
    }

    private IEnumerator DelayedLoading(int slotNumber)
    {
        yield return new WaitForSeconds(1f);

        LoadGame(slotNumber);

    }

    #endregion



    #endregion



    #region || ----------- To Binary Section --------- ||

    public void SaveGameDataToBinaryFile(AllGameData gameData, int slotNumber)
    {
        BinaryFormatter formatter = new BinaryFormatter();

        FileStream stream = new FileStream(binaryPath + fileName + slotNumber + ".bin", FileMode.Create);

        formatter.Serialize(stream, gameData);
        stream.Close();

        print("Data saved to" + binaryPath + fileName + slotNumber + ".bin");
    }

    public AllGameData LoadGameDataFromBinaryFile(int slotNumber)
    {

        if (File.Exists(binaryPath + fileName + slotNumber + ".bin"))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(binaryPath + fileName + slotNumber + ".bin", FileMode.Open);

            AllGameData data = formatter.Deserialize(stream) as AllGameData;
            stream.Close();


            print("Data loaded from" + binaryPath + fileName + slotNumber + ".bin");
            return data;
        }
        else
        {
            return null;
        }
    }

    #endregion


    #region || ----------- To Json Section --------- ||

    public void SaveGameDataToJsonFile(AllGameData gameData, int slotNumber)
    {
        string json = JsonUtility.ToJson(gameData);

        //string encrypted = EncryptionDecryption(json); 



        using (StreamWriter writer = new StreamWriter(jsonPathProject + fileName + slotNumber + ".json"))
        {
            writer.Write(json);
            print("Saved Game to Json file at :" + jsonPathProject + fileName + slotNumber + ".json");
        }
    }

    public AllGameData LoadGameDataFromJsonFile(int slotNumber)
    {
        using (StreamReader reader = new StreamReader(jsonPathProject + fileName + slotNumber + ".json"))
        {
            string json = reader.ReadToEnd();

            // string decryption = EncryptionDecryption(json);

            AllGameData data = JsonUtility.FromJson<AllGameData>(json);
            return data;
        }
    }

    #endregion

    #region || ----------- Settings Section --------- ||

    #region || ----------- Volume Settings --------- ||

    [System.Serializable]
    public class VolumeSettings
    {
        public float music;
        public float effects;
        public float master;
    }

    public void SaveVolumeSettings(float _music, float _effects, float _master)
    {
        VolumeSettings volumeSettings = new VolumeSettings
        { 
            music = _music,
            effects = _effects,
            master = _master
        };

        PlayerPrefs.SetString("Volume",JsonUtility.ToJson(volumeSettings));
        PlayerPrefs.Save();
    }

    public VolumeSettings LoadVolumeSettings()
    {
        return JsonUtility.FromJson<VolumeSettings>(PlayerPrefs.GetString("Volume"));   
    }
    #endregion



    #endregion

    #region || ----------- Encryption Section --------- ||

    public string EncryptionDecryption(string jsonString)
    {
        string keyword = "1234567";
        string result = "";

        for (int i = 0; i < jsonString.Length; i++)
        {
            result += (char)(jsonString[i] ^ keyword[i % keyword.Length]);
        }

        return result;
    }

    #endregion

    #region || ----------- Loading Section --------- ||

    public void ActivateLoadingScreen()
    {
        if (loadingScreen != null)
        {
            loadingScreen.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("SaveManager: 'loadingScreen' variable is not assigned in the Inspector!");
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //music for loading screen

        // animation

        // show
    }

    public void DisableLoadingScreen()
    {
        if (loadingScreen != null)
        {
            loadingScreen.gameObject.SetActive(false);
        }
    }

    #endregion

    #region || ----------- Utility --------- ||

    public bool DoesFileExists(int slotNumber)
    {
        if (isSavingJson)
        {
            if (System.IO.File.Exists(jsonPathProject + fileName + slotNumber + ".json"))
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
            if (System.IO.File.Exists(binaryPath + fileName + slotNumber + ".bin"))
            {
                return true; 
            }
            else
            {
                return false;
            }
        }
    }

    public void DeselectButton()
    {
        GameObject myEventSystem = GameObject.Find("EventSystem");
        myEventSystem.GetComponent<UnityEngine.EventSystems.EventSystem>().SetSelectedGameObject(null);
    }

    public bool CheckIsSlotEmpty(int slotNumber)
    {
        return !DoesFileExists(slotNumber);
    }

    #endregion
}

