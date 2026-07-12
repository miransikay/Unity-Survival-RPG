using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HydraBar : MonoBehaviour
{
    private Slider slider;
    public TextMeshProUGUI hydraCounter;

    public GameObject playerState;

    private float currentHydra, maxHydra;
    // Start is called before the first frame update
    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        currentHydra = playerState.GetComponent<PlayerState>().currentHydraPercent;
        maxHydra = playerState.GetComponent<PlayerState>().maxHydraPercent;

        float fillValue = currentHydra / maxHydra;
        slider.value = fillValue;

        hydraCounter.text = currentHydra + "%";
    }
}
