using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

[MovedFrom(true, sourceClassName: "AgacYonetici")]
public class TreeManager : MonoBehaviour
{
    // This script should be attached to the Player or a child object of the Player.
    // The attached object must have a Sphere Collider with "Is Trigger" checked.
    // The Radius value determines the activation distance for trees (e.g., 20-30 units).

    private void OnTriggerEnter(Collider other)
    {
        // When objects with the "Agac" tag enter the range
        if (other.CompareTag("Agac"))
        {
            // Find the ChoppableTree script
            ChoppableTree treeScript = other.GetComponent<ChoppableTree>();
            
            // If the script exists and is disabled, enable it
            if (treeScript != null && !treeScript.enabled)
            {
                treeScript.enabled = true;
                // Debug.Log("Tree activated: " + other.name);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // When objects with the "Agac" tag exit the range
        if (other.CompareTag("Agac"))
        {
            // Find the ChoppableTree script
            ChoppableTree treeScript = other.GetComponent<ChoppableTree>();
            
            // If the script exists and is enabled, disable it
            if (treeScript != null && treeScript.enabled)
            {
                treeScript.enabled = false;
                // Debug.Log("Tree deactivated: " + other.name);
            }
        }
    }
}
