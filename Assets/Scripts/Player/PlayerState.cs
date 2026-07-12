using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PlayerState : MonoBehaviour
{
    public static PlayerState Instance { get; set; }

    // Player Health 
    public float currentHealth;
    public float maxHealth;

    public bool isPlayerDead;
    public RespawnLocation registeredRespawnLocation;
    public event Action OnRespawnRegistered;

    public float currentCalories;
    public float maxCalories;

    float distanceTravelled = 0;
    Vector3 lastPosition;

    public GameObject playerBody;

    public float currentHydraPercent;
    public float maxHydraPercent;

    public bool isHydraActive;

    //PlayerOXygen

    public float currentOxygenPercent;
    public float maxOxygenPercent=100;
    public float oxygenDecreasedPerSecond=1f;
    private float oxygenTimer=0f;
    private float decreaseInterval=1f;


    public AudioSource playerAudioSource;
    public AudioClip playerPainSound;
    public AudioClip playerDeathSound;

    private float hurtSoundDelay = 2f;
    private float nextHurtTime = 0f;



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

    void Start()
    {
        currentHealth = maxHealth;
        currentCalories = maxCalories;
        currentHydraPercent = maxHydraPercent;

        currentOxygenPercent=maxOxygenPercent;


        StartCoroutine(decreaseHydration());

        // Sound Init
        if (SoundManager.Instance != null)
        {
            if (playerAudioSource != null) playerAudioSource.volume = SoundManager.Instance.EffectsVolume;
            SoundManager.Instance.OnEffectsVolumeChanged += OnEffectsVolumeChanged;
        }
    }

    private void OnDestroy()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.OnEffectsVolumeChanged -= OnEffectsVolumeChanged;
        }
    }

    private void OnEffectsVolumeChanged(float volume)
    {
        if (playerAudioSource != null) playerAudioSource.volume = volume;
    }

    IEnumerator decreaseHydration()
    {
        while (true)
        {
            // Hydration Logic
            if (currentHydraPercent > 0)
            {
                currentHydraPercent -= 1;
                // Clamp to 0
                if (currentHydraPercent < 0) currentHydraPercent = 0;
            }
            else
            {
                // Thirst Damage
                TakeDamage(5); // User requested 5 damage every 10 seconds
            }

            // Starvation Logic (Check if empty)
            if (currentCalories <= 0)
            {
                currentCalories = 0; // Ensure it stays 0
                TakeDamage(5); // User requested 5 damage every 10 seconds
            }

            yield return new WaitForSeconds(10);
        }
    }
        // Update is called once per frame
    void Update()
    {

        if(playerBody.GetComponent<PlayerMovement>().isUnderWater)
        {
            oxygenTimer +=Time.deltaTime;

            if(oxygenTimer>=decreaseInterval)
            {
                DecreaseOxygen();
                oxygenTimer=0;

            }
        }




            distanceTravelled += Vector3.Distance(playerBody.transform.position, lastPosition);
            lastPosition = playerBody.transform.position;

            if (distanceTravelled >= 5)
            {
                distanceTravelled = 0;
                currentCalories -= 1;
            }



        if (Input.GetKeyDown(KeyCode.N) && !isPlayerDead)
        {
            TakeDamage(10);
        }
    }
    public void setHealth(float newHealth)
    {
        currentHealth = newHealth;
    }

    public void setCalories(float newCalories)
    {
        currentCalories = newCalories;
    }

    public void setHydration(float newHydration)
    {
        currentHydraPercent = newHydration;
    }

    private void DecreaseOxygen()
    {
        currentOxygenPercent -=oxygenDecreasedPerSecond*decreaseInterval;
        
        
        if(currentOxygenPercent<=0)
        {
            currentOxygenPercent=0;
            TakeDamage(5); 


        }

    }

    public void TakeDamage(int damage)
    {
        currentHealth-=damage;

        if(currentHealth<=0 && isPlayerDead ==false)
        {
            Debug.Log("Player is dead");
            PlayerDead();
        }
        else
        {
            if (currentHealth > 0 && Time.time >= nextHurtTime)
            {
                
                playerAudioSource.PlayOneShot(playerPainSound);
                Debug.Log("Player is hurt");
                nextHurtTime = Time.time + hurtSoundDelay;
            }
        }

    }

    [Header("Death Settings")]
    public GameObject deathUI; // Inspector'dan atanacak

    public void PlayerDead()
    {
        isPlayerDead = true;
        if (playerAudioSource != null && playerDeathSound != null)
            playerAudioSource.PlayOneShot(playerDeathSound);

        // Show Death UI
        if (deathUI != null)
            deathUI.SetActive(true);

        RespawnPlayer();
    }

    public void RespawnPlayer()
    {
        StartCoroutine(RespawnCoroutine());
    }

    public IEnumerator RespawnCoroutine()
    {
        playerBody.GetComponent<PlayerMovement>().enabled = false;
        var mouseMove = playerBody.GetComponent<MouseMovement>();
        if (mouseMove != null) mouseMove.enabled = false;

        // Clear Inventory
        ClearInventory();

        // Determine spawn position
        Vector3 spawnPosition;
        if (registeredRespawnLocation != null)
        {
            spawnPosition = registeredRespawnLocation.GetSpawnPosition();
        }
        else
        {
            // Random spawn on Terrain
            spawnPosition = GetRandomTerrainPosition();
        }

        playerBody.transform.position = spawnPosition;

        // Reset stats
        currentHealth = maxHealth;
        currentCalories = maxCalories;
        currentHydraPercent = maxHydraPercent;
        currentOxygenPercent = maxOxygenPercent;

        yield return new WaitForSeconds(5f); // Give player time to read death UI

        // Hide Death UI
        if (deathUI != null)
            deathUI.SetActive(false);

        isPlayerDead = false;

        playerBody.GetComponent<PlayerMovement>().enabled = true;
        if (mouseMove != null) mouseMove.enabled = true;
    }

    private void ClearInventory()
    {
        if (InventorySystem.Instance == null) return;
        
        // Clear all items from inventory slots
        foreach (var slot in InventorySystem.Instance.slotList)
        {
            if (slot != null && slot.itemInSlot != null)
            {
                Destroy(slot.itemInSlot.gameObject);
                slot.itemInSlot = null;
            }
        }
        
        // Clear quickslots
        if (EquipSystem.Instance != null)
        {
            foreach (var slot in EquipSystem.Instance.quickSlotsList)
            {
                foreach (Transform child in slot.transform)
                {
                    Destroy(child.gameObject);
                }
            }
            EquipSystem.Instance.itemList.Clear();
        }
        
        InventorySystem.Instance.itemList.Clear();
        InventorySystem.Instance.ReCalculateList();
    }

    private Vector3 GetRandomTerrainPosition()
    {
        Terrain terrain = Terrain.activeTerrain;
        if (terrain == null)
        {
            Debug.LogWarning("[PlayerState] No active terrain found. Spawning at origin.");
            return new Vector3(0, 10, 0);
        }

        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        // Random X and Z within terrain bounds
        float randomX = UnityEngine.Random.Range(terrainPos.x + 50, terrainPos.x + terrainData.size.x - 50);
        float randomZ = UnityEngine.Random.Range(terrainPos.z + 50, terrainPos.z + terrainData.size.z - 50);
        
        // Get terrain height at that position
        float terrainHeight = terrain.SampleHeight(new Vector3(randomX, 0, randomZ));
        
        return new Vector3(randomX, terrainHeight + terrainPos.y + 2f, randomZ);
    }

    internal void SetRegisteredLocation(RespawnLocation respawnLocation)
    {
        registeredRespawnLocation = respawnLocation;
        OnRespawnRegistered?.Invoke();
    }

    public void Sleep()
    {
        currentHealth = maxHealth;
        currentCalories = maxCalories;
        currentHydraPercent = maxHydraPercent;
    }
}
