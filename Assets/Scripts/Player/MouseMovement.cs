using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    float xRotation = 0f;
    float YRotation = 0f;

    void Start()
    {
        // Prevents GPU from running at 80%+ and reduces FPS fluctuations
        Application.targetFrameRate = 240;
    }

    void Update()
    {
        // Sadece envanter kapalıyken çalış
        // Check for null instances to avoid NRE if systems are missing or initializing
        bool isInventoryOpen = InventorySystem.Instance != null && InventorySystem.Instance.isOpen;
        bool isCraftingOpen = CraftingSystem.Instance != null && CraftingSystem.Instance.isOpen;
        bool isMenuOpen = MenuManager.Instance != null && MenuManager.Instance.isMenuOpen;
        bool isStorageUIOpen = StorageManager.Instance != null && StorageManager.Instance.storageUIOpen;
        bool isCampfireUIOpen = CampfireUIManager.Instance != null && CampfireUIManager.Instance.isUiOpen;

        if (!isInventoryOpen && !isCraftingOpen && !isMenuOpen && !isStorageUIOpen && !isCampfireUIOpen)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            YRotation += mouseX;

            transform.localRotation = Quaternion.Euler(xRotation, YRotation, 0f);
        }
    }
}
