using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ChoppableTree : MonoBehaviour
{
    public bool playerInRange;
    public bool canBeChopped;
    public float treeHealth;
    public float treeMaxHealth;
    public Animator animator;
    public float caloriesSpentChoppingWood = 20;
    
    [Header("Chopped Tree Prefab")]
    public GameObject choppedTreePrefab; // Assign specific chopped prefab here

    // Prevents rapid consecutive hits
    private bool isChopping = false;

    void Start()
    {
        treeHealth = treeMaxHealth;
        // Hierarchy check and Animator retrieval
        if (transform.parent != null && transform.parent.parent != null)
        {
            animator = transform.parent.parent.GetComponent<Animator>();
        }

        // Performance Optimization: Disable script on start.
        // TreeManager.cs will enable this script when the player is nearby.
        // We do NOT disable the Collider because SelectionManager (Raycast) and TreeManager (Trigger) require it.
        this.enabled = false; 
    }

    void Update()
    {
        if (canBeChopped)
        {
            GlobalState.Instance.resourceHealth = treeHealth;
            GlobalState.Instance.resourceMaxHealth = treeMaxHealth;
        }
    }

    public void GetHit() 
    {
        if (!EquipSystem.Instance.IsHoldingWeapon())
        {
             Debug.Log("Tree hit prevented: No weapon equipped.");
             return;
        }

        // Start and lock the chopping process
        isChopping = true;
        
        // Start animation immediately for visual feedback
        if (animator != null)
        {
            animator.SetTrigger("shake");
        }

        // Start Coroutine to timing the damage with the swing hit point
        StartCoroutine(HitCooldown());
        
        Debug.Log("GetHit Called on " + gameObject.name);
    }

    // Handles hit cooldown and timings for applying damage
    private IEnumerator HitCooldown()
    {
        // Wait for axe swing to contact the tree (e.g., 0.6 seconds)
        yield return new WaitForSeconds(0.6f);

        // Apply damage and spend calories
        treeHealth -= 1;
        PlayerState.Instance.currentCalories -= caloriesSpentChoppingWood;

        if (treeHealth <= 0)
        {
            TreeIsDead();
        }

        // Wait a short duration before allowing the next hit
        yield return new WaitForSeconds(0.4f); 
        isChopping = false;
    }

    void TreeIsDead()
    {
        // Safe parent hierarchy lookup
        Transform grandParent = null;
        if (transform.parent != null)
            grandParent = transform.parent.parent;

        if (grandParent == null)
        {
            Debug.LogError("ChoppableTree: Tree hierarchy is missing parents! Cannot find root.");
            return;
        }

        Vector3 treePosition = grandParent.position; 
        Quaternion treeRotation = grandParent.rotation;

        // Disable UI selection
        SelectionManager.Instance.selectedTree = null;
        SelectionManager.Instance.chopHolder.gameObject.SetActive(false);

        // Destroy the old tree
        Destroy(grandParent.gameObject);

        // Instantiate the chopped version (logs, stump)
        if (choppedTreePrefab != null)
        {
            Transform superRoot = grandParent.parent;
            
            GameObject brokenTree = Instantiate(choppedTreePrefab,
                new Vector3(treePosition.x, treePosition.y, treePosition.z), treeRotation);
            
            if (superRoot != null)
            {
                brokenTree.transform.SetParent(superRoot);
            }

            // Set up tree regrowth data
            RegrowTree regrow = brokenTree.GetComponent<RegrowTree>();
            if (regrow != null)
            {
                regrow.dayOfRegrowth = TimeManager.Instance.dayInGame + 2;
            }
        }
    }
}