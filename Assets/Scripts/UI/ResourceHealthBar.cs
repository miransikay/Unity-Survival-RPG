using UnityEngine;
using UnityEngine.UI;

public class ResourceHealthBar : MonoBehaviour
{
    private Slider slider;
    private GlobalState stateScript;

    [Header("Ayarlar")]
    public GameObject globalState; // Müdahale etmezsen otomatik bulur

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        // If null in Inspector, search for GlobalState on parent object
        if (globalState == null)
        {
            stateScript = GetComponentInParent<GlobalState>();
            if (stateScript != null) globalState = stateScript.gameObject;
        }
        else
        {
            stateScript = globalState.GetComponent<GlobalState>();
        }

        if (stateScript == null)
        {
            Debug.LogError("ResourceHealthBar: GlobalState not found! Ensure this script is attached to the bear object.");
        }
    }

    void Update() 
    {
        if (stateScript != null && slider != null)
        {
            // Fetch values on every frame and normalize for Slider (0 to 1 range)
            float current = stateScript.resourceHealth;
            float max = stateScript.resourceMaxHealth;

            if (max > 0)
            {
                slider.value = current / max;
            }
        }
    }
}