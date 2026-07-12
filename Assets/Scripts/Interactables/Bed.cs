using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(RespawnLocation))]
public class Bed : MonoBehaviour
{
    [Header("UI & References")]
    [SerializeField] private GameObject sleepUI;
    [SerializeField] private TextMeshProUGUI dayCountText;
    [SerializeField] private Transform spawnPoint;
    
    // REMOVED: serialized field for DayNight, using TimeManager instead
    // [SerializeField] private DayNight dayNightSystem; 

    [Header("Settings")]
    [SerializeField] private float sleepTargetHour = 9f;
    [SerializeField] private float startSleepHour = 21f;
    [SerializeField] private float endSleepHour = 5f;

    public bool playerInRange;

    private void Start()
    {
        // 1. Auto-config Spawn Point (If missing)
        if (spawnPoint == null)
        {
            // Create a child object offset by X units
            GameObject sp = new GameObject("SpawnPoint");
            sp.transform.SetParent(this.transform);
            sp.transform.localPosition = new Vector3(2f, 0, 0); // Offset to the side
            spawnPoint = sp.transform;
        }

            // Improved Find: Look for inactive objects too
            var allTransforms = Resources.FindObjectsOfTypeAll<RectTransform>();
            foreach (var t in allTransforms)
            {
                if (t.gameObject.scene.IsValid())
                {
                    if (t.gameObject.name == "SleepPanel")
                    {
                        sleepUI = t.gameObject;
                        dayCountText = sleepUI.GetComponentInChildren<TextMeshProUGUI>();
                    }
                    else if (t.gameObject.name == "DontSleepPanel")
                    {
                        dontSleepUI = t.gameObject;
                    }
                }
            }
    }

    private void Update()
    {
        if (PlayerState.Instance == null || PlayerState.Instance.playerBody == null) return;

        float distance = Vector3.Distance(PlayerState.Instance.playerBody.transform.position, transform.position);
        playerInRange = distance < 4f;

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TrySleep();
        }
    }

    [SerializeField] private GameObject dontSleepUI;

    // ... (existing helper methods)

    public void TrySleep()
    {
        if (TimeManager.Instance == null) return;

        float currentHour = TimeManager.Instance.GetCurrentHour();

        if (currentHour >= startSleepHour || currentHour <= endSleepHour)
        {
            StartCoroutine(SleepRoutine());
        }
        else
        {
            StartCoroutine(ShowDontSleepWarning());
        }
    }

    private IEnumerator ShowDontSleepWarning()
    {
        if (dontSleepUI != null)
        {
            dontSleepUI.SetActive(true);
            yield return new WaitForSeconds(2f);
            dontSleepUI.SetActive(false);
        }
        else
        {
            Debug.Log($"Cannot sleep now. Time: {TimeManager.Instance.GetCurrentHour():F1}");
        }
    }

    private IEnumerator SleepRoutine()
    {
        // 1. Activate UI
        if (sleepUI != null) 
            sleepUI.SetActive(true);

        // 2. Set Time & Day
        // We set time to morning
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetTime(sleepTargetHour);
            TimeManager.Instance.TriggerNextDay();

            if (dayCountText != null)
            {
                dayCountText.text = $"Day {TimeManager.Instance.dayInGame}";
            }
        }

        // Refill stats
        if (PlayerState.Instance != null)
        {
            PlayerState.Instance.Sleep();
        }

        // 3. Save & Respawn
        // 3. Save & Respawn
        if (SaveManager.Instance != null)
        {
            Debug.Log("Attempting to Save Game...");
            SaveManager.Instance.SaveGame(1);
            UpdateSaveDescription(1);
        }

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        GetComponent<RespawnLocation>().RegisterLocation(spawnPos);

        // 4. Wait
        yield return new WaitForSeconds(3f);

        // 5. Disable UI
        if (sleepUI != null) 
            sleepUI.SetActive(false);
    }

    private void UpdateSaveDescription(int slotNumber)
    {
        System.DateTime dt = System.DateTime.Now;
        string time = dt.ToString("yyyy-MM-dd HH:mm");
        string description = "Saved Game " + slotNumber + " | " + time;
        PlayerPrefs.SetString("Slot" + slotNumber + "Description", description);
    }
}
