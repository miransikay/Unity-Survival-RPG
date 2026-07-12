using UnityEngine;
using UnityEngine.Serialization;

public class TriggerDoor : MonoBehaviour
{
    [Header("Settings")]
    [FormerlySerializedAs("etkilesimMesafesi")]
    [SerializeField] private float interactionDistance = 3f;

    [HideInInspector]
    public bool isDoorOpen = false;

    // Computed property: Calculates range dynamically, removing the need for Update()
    public bool playerInRange
    {
        get
        {
            if (PlayerState.Instance != null && PlayerState.Instance.playerBody != null)
            {
                return Vector3.Distance(PlayerState.Instance.playerBody.transform.position, transform.position) <= interactionDistance;
            }
            return false;
        }
    }

    private void Start()
    {
        if (myDoor == null) myDoor = GetComponent<Animator>();
    }

    [SerializeField] private Animator myDoor = null;

    // ToggleDoor is now the only entry point for interaction
    public void ToggleDoor()
    {
        if (myDoor == null)
        {
            Debug.LogError("[TriggerDoor] Animator reference is MISSING!");
            return;
        }

        if (PlayerState.Instance == null || PlayerState.Instance.playerBody == null)
        {
            Debug.LogError("[TriggerDoor] PlayerState or PlayerBody is missing!");
            return;
        }

        // If the door is already open, close it
        if (isDoorOpen)
        {
            isDoorOpen = false;
            // Note: "acildimi" is kept to match the Animator Controller parameter name
            myDoor.SetBool("acildimi", false);
            Debug.Log("[TriggerDoor] Closing Door.");
        }
        else // If the door is closed, calculate direction and open it
        {
            isDoorOpen = true;

            // Direction calculation: Dot Product
            // Angle between the forward vector and the vector pointing to the player
            Vector3 directionToPlayer = (PlayerState.Instance.playerBody.transform.position - transform.position).normalized;
            float dotProduct = Vector3.Dot(transform.forward, directionToPlayer);

            // dotProduct > 0: Player is in front of the door (Forward direction) -> Open inward (Value 2)
            // dotProduct < 0: Player is behind the door -> Open outward (Value 1)
            // Note: "yon" is kept to match the Animator Controller parameter name
            int directionValue = (dotProduct > 0) ? 2 : 1;

            myDoor.SetInteger("yon", directionValue);
            myDoor.SetBool("acildimi", true);
            
            Debug.Log($"[TriggerDoor] Opening Door. Dot: {dotProduct}. Direction Param: {directionValue}");
        }
    }
}
