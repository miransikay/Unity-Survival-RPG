using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwimArea : MonoBehaviour
{

    public GameObject oxygenBar;




    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            other.GetComponent<PlayerMovement>().isSwimming=true;

        }

        if(other.CompareTag("MainCamera"))
        {
            other.GetComponentInParent<PlayerMovement>().isUnderWater=true;
            oxygenBar.SetActive(true);
            PlayerState.Instance.currentOxygenPercent=100f;
            
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            other.GetComponent<PlayerMovement>().isSwimming=false;

        }
        if(other.CompareTag("MainCamera"))
        {
            other.GetComponentInParent<PlayerMovement>().isUnderWater=false;

        }

    }
}
