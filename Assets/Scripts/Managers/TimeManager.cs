using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{

    public static TimeManager Instance {get; set;} 

    private void Awake()
    {
        if(Instance != null&&Instance!=this)
        {
            Destroy(gameObject);

        }
        else
        {
            Instance=this;
        }
    }

    private void Start()
    {

        dayUI.text=$"Day:{dayInGame}";
    }

    public int dayInGame=1;
    public TextMeshProUGUI dayUI;

    [SerializeField] private DayNight dayNightSystem;

    public void SetTime(float hour)
    {
        if (dayNightSystem != null)
        {
            dayNightSystem.currentTimeOfDay = hour / 24f;
        }
        else
        {
            Debug.LogError("TimeManager: DayNight System not assigned!");
        }
    }

    public float GetCurrentHour()
    {
         if (dayNightSystem != null)
        {
            return dayNightSystem.currentTimeOfDay * 24f;
        }
        return 0;
    }

    public void TriggerNextDay()
    {
        dayInGame+=1;
        dayUI.text=$"Day:{dayInGame}";
    }
}
