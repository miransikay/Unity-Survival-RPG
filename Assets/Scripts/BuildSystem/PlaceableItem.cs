using System.Collections.Generic;
using UnityEngine;

public class PlacebleItem : MonoBehaviour
{
    // Validation
    [SerializeField] bool isGrounded;
    [SerializeField] bool isOverlappingItems;
    public bool isValidToBeBuilt;
    public bool alignToSlope = true;

    public BoxCollider solidCollider;
    private Outline outline;

    private void Start()
    {
        outline = GetComponent<Outline>();
    }

    void Update()
    {
        if (isGrounded && isOverlappingItems == false)
        {
            isValidToBeBuilt = true;
        }
        else
        {
            isValidToBeBuilt = false;
        }

        // Raycast from the box's position towards its center

            // Improved Raycast: Start slightly above and cast down further
        if (solidCollider != null)
        {
            // Calculate distance from transform position to the bottom of the collider
            float distToBottom = solidCollider.bounds.extents.y;
            // Improved Raycast: Start slightly above and cast down further
            // Include Default layer to find Foundations
            if (Physics.Raycast(solidCollider.bounds.center, Vector3.down, out RaycastHit groundHit, distToBottom + 0.2f, LayerMask.GetMask("Ground", "Default")))
            {
                bool isGround = groundHit.transform.CompareTag("Ground");
                bool isFoundation = groundHit.transform.CompareTag("placedFoundation") ||
                                    (groundHit.transform.parent != null && groundHit.transform.parent.CompareTag("placedFoundation")) ||
                                    (groundHit.transform.root != groundHit.transform && groundHit.transform.root.CompareTag("placedFoundation"));

                if (isGround || isFoundation)
                {
                    isGrounded = true;
                }
                else
                {
                    isGrounded = false;
                }
            }
            else
            {
                isGrounded = false;
            }
        }
        else
        {
            // Fallback for items without solidCollider assigned
            if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit groundHit, 2f, LayerMask.GetMask("Ground", "Default")))
            {
                bool isGround = groundHit.transform.CompareTag("Ground");
                bool isFoundation = groundHit.transform.CompareTag("placedFoundation") ||
                                    (groundHit.transform.parent != null && groundHit.transform.parent.CompareTag("placedFoundation")) ||
                                    (groundHit.transform.root != groundHit.transform && groundHit.transform.root.CompareTag("placedFoundation"));

                if (isGround || isFoundation)
                {
                    isGrounded = true;
                }
                else
                {
                    isGrounded = false;
                }
            }
            else
            {
                isGrounded = false;
            }
        }

        if (PlacementSystem.Instance != null && PlacementSystem.Instance.inPlacementMode)
        {
            UpdatePlacementRotation();
        }
    }

    private void UpdatePlacementRotation()
    {
        // Define ray origin
        Vector3 rayOrigin = transform.position + Vector3.up;
        if (solidCollider != null) rayOrigin = solidCollider.bounds.center;

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Ground", "Default")))
        {
            if (alignToSlope)
            {
                // Align to ground normal (Existing behavior)
                Vector3 currentAlignmentDir = transform.TransformDirection(alignmentAxis);
                Quaternion newRotation = Quaternion.FromToRotation(currentAlignmentDir, hit.normal) * transform.rotation;
                transform.rotation = Quaternion.Slerp(transform.rotation, newRotation, Time.deltaTime * 10f);
            }
            else
            {
                // Align to World Up (Flat behavior)
                // We want to keep the object's Y rotation (facing direction) but reset X/Z tilt
                // The easiest way is to align its Up vector to World Up
                Vector3 currentUp = transform.up;
                Quaternion newRotation = Quaternion.FromToRotation(currentUp, Vector3.up) * transform.rotation;
                transform.rotation = Quaternion.Slerp(transform.rotation, newRotation, Time.deltaTime * 10f);
            }
        }
    }

    // Change default to Up, but allow user to change to Forward (0,0,1) for Bed
    public Vector3 alignmentAxis = Vector3.up; 

    #region || --- On Triggers --- |
    private void OnTriggerEnter(Collider other)
    {
        bool isGround = other.CompareTag("Ground");
        bool isFoundation = other.CompareTag("placedFoundation") || 
                            (other.transform.parent != null && other.transform.parent.CompareTag("placedFoundation")) ||
                            (other.transform.root != other.transform && other.transform.root.CompareTag("placedFoundation"));

        if ((isGround || isFoundation) && PlacementSystem.Instance.inPlacementMode)
        {
             isGrounded = true;
        }

        if (other.CompareTag("Tree") || other.CompareTag("pickable"))
        {
            isOverlappingItems = true;
        }
    }
    #endregion

    private void OnTriggerExit(Collider other)
    {
        bool isGround = other.CompareTag("Ground");
        bool isFoundation = other.CompareTag("placedFoundation") || 
                            (other.transform.parent != null && other.transform.parent.CompareTag("placedFoundation")) ||
                            (other.transform.root != other.transform && other.transform.root.CompareTag("placedFoundation"));

        if ((isGround || isFoundation) && PlacementSystem.Instance.inPlacementMode)
        {
            isGrounded = false;
        }

        if (other.CompareTag("Tree") || other.CompareTag("pickable") && PlacementSystem.Instance.inPlacementMode)
        {
            isOverlappingItems = false;
        }
    }

    #region || --- Set Outline Colors --- |
    public void SetInvalidColor()
    {
        if (outline != null)
        {
            outline.enabled = true;
            outline.OutlineColor = Color.red;
        }

    }

    public void SetValidColor()
    {
        if (outline != null)
        {
            outline.enabled = true;
            outline.OutlineColor = Color.green;
        }
    }

    public void SetDefaultColor()
    {
        if (outline != null)
        {
            outline.enabled = false;
        }
    }
    #endregion
}