using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 12f;
    public float gravity;
    public float jumpHeight = 3f;
    public float walkingGravity = -9.81f * 2;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public bool isSwimming;
    public float swimmingGravity = -0.5f;
    public bool isUnderWater;

    Vector3 velocity;
    bool isGrounded;

    private Vector3 lastPosition = new Vector3(0f, 0f, 0f);
    public bool isMoving;

    void Update()
    {
        // Check if Managers exist before accessing them to prevent NullReference
        bool isStorageOpen = StorageManager.Instance != null && StorageManager.Instance.storageUIOpen;
        bool isCampfireOpen = CampfireUIManager.Instance != null && CampfireUIManager.Instance.isUiOpen;

        if (isStorageOpen == false && isCampfireOpen == false)
        {
            // Movement();
        }

        if (isSwimming)
        {
            if (isUnderWater)
            {
                gravity = swimmingGravity;
            }
            else
            {
                velocity.y = 0;
            }
        }
        else
        {
            gravity = walkingGravity;
        }

        // Check if player is grounded
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Calculate movement vector
        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        // Jump control
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // --- AUDIO AND MOVEMENT CONTROL ---
        
        // If we are grounded and pressing movement keys (position changed and grounded is true)
        if (lastPosition != gameObject.transform.position && isGrounded == true)
        {
            isMoving = true;
            
            if (SoundManager.Instance != null && SoundManager.Instance.grassWalkSound != null)
                SoundManager.Instance.PlaySound(SoundManager.Instance.grassWalkSound);
        }
        else
        {
            isMoving = false;
            if (SoundManager.Instance != null && SoundManager.Instance.grassWalkSound != null)
                SoundManager.Instance.grassWalkSound.Stop();
        }

        lastPosition = gameObject.transform.position;
    }
}