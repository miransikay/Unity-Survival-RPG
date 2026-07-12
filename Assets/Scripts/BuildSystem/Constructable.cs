using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Constructable : MonoBehaviour
{
    // Validation
    public bool isGrounded;
    public bool isOverlappingItems;
    public bool isValidToBeBuilt;
    public bool detectedGhostMember; // Yaz�m hatas� d�zeltildi: Member

    public bool isActive = false;

    // Material related
    private Renderer mRenderer;
    public Material redMaterial;
    public Material greenMaterial;
    public Material defaultMaterial;

    public List<GameObject> ghostList = new List<GameObject>();
    public BoxCollider solidCollider;

    private void Start()
    {
        mRenderer = GetComponent<Renderer>();
        if (mRenderer == null) mRenderer = GetComponentInChildren<Renderer>();

        if (mRenderer != null) mRenderer.material = defaultMaterial;

        foreach (Transform child in transform)
        {
            ghostList.Add(child.gameObject);
        }
    }

    void Update()
    {
        // TAVAN VE DUVAR ���N �ZEL MANTIK:
        // E�er bu bir Foundation de�ilse (isGrounded gerekmiyorsa) 
        // veya bir Ghost �zerindeyse ge�erli say.
        if (gameObject.name == "FoundationModel")
        {
            isValidToBeBuilt = isGrounded && !isOverlappingItems;
        }
        else // If WallModel, DoorModel or CeilingModel
        {
            // Tavan ve duvarlar�n yere de�mesine gerek yok, 
            // sadece �ak��ma olmas�n ve bir ghost taraf�ndan �ekilsin (ConstructionManager hallediyor)
            isValidToBeBuilt = !isOverlappingItems;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground") && isActive)
        {
            isGrounded = true;
        }

        if ((other.CompareTag("Tree") || other.CompareTag("pickable")) && isActive)
        {
            isOverlappingItems = true;
        }

        // T�M GHOST T�RLER�N� ALGILA:
        if ((other.CompareTag("ghost") || other.CompareTag("wallGhost") || other.CompareTag("ceilingGhost")) && isActive)
        {
            detectedGhostMember = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground") && isActive)
        {
            isGrounded = false;
        }

        if ((other.CompareTag("Tree") || other.CompareTag("pickable")) && isActive)
        {
            isOverlappingItems = false;
        }

        if ((other.CompareTag("ghost") || other.CompareTag("wallGhost") || other.CompareTag("ceilingGhost")) && isActive)
        {
            detectedGhostMember = false;
        }
    }

    // Renk de�i�tirme metodlar� ayn� kalabilir...
    public void SetInvalidColor() { if (mRenderer != null) mRenderer.material = redMaterial; }
    public void SetValidColor() { if (mRenderer != null) mRenderer.material = greenMaterial; }
    public void SetDefaultColor() { if (mRenderer != null) mRenderer.material = defaultMaterial; }

    public void ExtractGhostMembers()
    {
        foreach (GameObject item in ghostList)
        {
            item.transform.SetParent(transform.parent, true);
            GhostItem ghostScript = item.gameObject.GetComponent<GhostItem>();
            if (ghostScript != null)
            {
                ghostScript.solidCollider.enabled = false;
                ghostScript.isPlaced = true;
            }
        }
    }
}