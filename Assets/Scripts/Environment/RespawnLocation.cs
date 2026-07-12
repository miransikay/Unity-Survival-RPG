using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnLocation : MonoBehaviour
{
    public bool isRegistered = false;
    public GameObject indicator;
    private Vector3 targetSpawnPosition;

    public Vector3 GetSpawnPosition()
    {
        return targetSpawnPosition != Vector3.zero ? targetSpawnPosition : transform.position;
    }

    private void Start()
    {
        PlayerState.Instance.OnRespawnRegistered += UnRegisterLocation;
    }

    public void RegisterLocation(Vector3 positionOverride)
    {
        targetSpawnPosition = positionOverride;
        PerformRegistration();
    }

    // Original method used by internal Trigger
    private void RegisterLocation()
    {
        targetSpawnPosition = transform.position;
        PerformRegistration();
    }

    private void PerformRegistration()
    {
        PlayerState.Instance.SetRegisteredLocation(this);
        isRegistered = true;
        if (indicator != null) indicator.SetActive(true);
    }

    private void UnRegisterLocation()
    {
        if (PlayerState.Instance.registeredRespawnLocation != this)
        {
            isRegistered = false;
            if (indicator != null) indicator.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.F))
        {
            if (!isRegistered)
            {
                RegisterLocation();
            }
        }
    }
}
