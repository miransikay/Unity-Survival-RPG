using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DayNight : MonoBehaviour
{
    // Değişkenler burada (class seviyesinde) tanımlanmalı
    public Light directionalLight;
    public float dayDurationInSeconds = 24.0f;
    public int currentHour;
    public List<SkyboxTimeMapping> timeMappings;
    float blendedValue=0.0f;
    bool lockNextDayTigger=false;
    

    public TextMeshProUGUI timeUI;

    public float currentTimeOfDay = 0.35f; // Must remain here for accessibility within Update

    void Start()
    {
        // Usually only initial values are assigned in Start, or it is left empty
    }

    void Update()
    {
        // Zamanı ilerlet
        currentTimeOfDay += Time.deltaTime / dayDurationInSeconds;
        currentTimeOfDay %= 1;

        // Saati hesapla
        currentHour = Mathf.FloorToInt(currentTimeOfDay * 24);
        timeUI.text=$"{currentHour}:00";

        // Güneşin (Işığın) rotasyonunu ayarla
        if (directionalLight != null)
        {
            directionalLight.transform.rotation = Quaternion.Euler(new Vector3((currentTimeOfDay * 360) - 90, 170, 0));
        }

        UpdateSkybox();
    }

    private void UpdateSkybox()
    {
        if (timeMappings == null) return;

        Material currentSkybox = null;
        foreach (SkyboxTimeMapping mapping in timeMappings)
        {
            if (currentHour == mapping.hour)
            {
                currentSkybox = mapping.skyboxMaterial;
                
                if(currentSkybox.shader != null)
                {
                    if(currentSkybox.shader.name=="Custom/SkyboxTransition")
                    {
                        blendedValue+=Time.deltaTime;
                        blendedValue=Mathf.Clamp01(blendedValue);

                        currentSkybox.SetFloat("_TransitionFactor", blendedValue);

                    }
                    else
                    {
                        blendedValue=0;
                    }
                }

                break;
            }
        }

        if(currentHour==0 && lockNextDayTigger==false)
        {
            TimeManager.Instance.TriggerNextDay();
            lockNextDayTigger=true;
        }



        if(currentHour!=0)
        {
            lockNextDayTigger=false;
        }


        if (currentSkybox != null)
        {
            RenderSettings.skybox = currentSkybox;
        }
    }
}

[System.Serializable] // Required to display the list in the Unity Inspector
public class SkyboxTimeMapping
{
    public string phaseName;
    public int hour;
    public Material skyboxMaterial;
}