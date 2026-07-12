using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Animal : MonoBehaviour
{
    public string animalName;
    public bool playerInRange;

    public event Action OnDeath;
    
    [Header("Health Settings")]
    [SerializeField] float currentHealth;
    [SerializeField] float maxHealth;
    public bool isDead;
    public Slider healthBarSlider;

    [Header("Sounds")]
    [SerializeField] AudioSource soundChannel;
    [SerializeField] AudioClip rabbitHitAndScream;
    [SerializeField] AudioClip rabbitHitAndDie;
    [SerializeField] AudioClip rabbitAttack;

    [Header("Effects & Components")]
    public GameObject blood; 
    [SerializeField] string bloodSpreadTriggerName = "Spread"; 
    private Animator animator;
    private NavMeshAgent agent; 
    private Transform playerTransform; 

    public event Action OnDestroyed;

    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(); 
        
        agent = GetComponent<NavMeshAgent>(); 
        
        // CRITICAL FIX: Force agent onto NavMesh to prevent errors
        if (agent != null && NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 3.0f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        if (blood != null) blood.SetActive(false);
        if (healthBarSlider != null) healthBarSlider.gameObject.SetActive(false); 

        // Sound Init
        if (SoundManager.Instance != null)
        {
            if (soundChannel != null) soundChannel.volume = SoundManager.Instance.EffectsVolume;
            SoundManager.Instance.OnEffectsVolumeChanged += OnEffectsVolumeChanged;
        }         
    }

    private void OnDestroy()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.OnEffectsVolumeChanged -= OnEffectsVolumeChanged;
        }
    }

    private void OnEffectsVolumeChanged(float volume)
    {
        if (soundChannel != null) soundChannel.volume = volume;
    }

    private void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            Die();
            return;
        }

        // SAFETY CHECK: Execute only if agent is active and on NavMesh
        if (!isDead && agent != null && agent.isOnNavMesh && animator != null)
        {
            float currentSpeed = agent.velocity.magnitude;
            bool walking = currentSpeed > 0.1f;

            // Animator parametresi: "iswalking" (Küçük harf olduğuna dikkat!)
            animator.SetBool("iswalking", walking);

            if (playerTransform != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

                // Yerinde koşma engelleyici
                if (distanceToPlayer <= agent.stoppingDistance + 0.5f) 
                {
                    if (!agent.isStopped) agent.isStopped = true; 
                    animator.SetBool("iswalking", false);
                }
                else
                {
                    if (agent.isStopped) agent.isStopped = false;
                }
            }
        }
    }

    public void PlayAttackSound()
    {
        if (soundChannel != null && rabbitAttack != null)
            soundChannel.PlayOneShot(rabbitAttack);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        healthBarSlider.value = currentHealth / maxHealth;
        
        if (currentHealth <= 0) Die();
        else HandleHit();
    }

    private void HandleHit()
    {
        if (soundChannel != null && rabbitHitAndScream != null)
            soundChannel.PlayOneShot(rabbitHitAndScream);
        if (animator != null) animator.SetTrigger("HURT");
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        OnDeath?.Invoke();

        if (animator != null) 
        {
            animator.enabled = true; 
            animator.SetTrigger("isDead"); 
            animator.applyRootMotion = false; 
        }

        if (blood != null && gameObject.scene.IsValid())
        {
            blood.SetActive(true);
            blood.transform.SetParent(null); 
            blood.transform.position = new Vector3(transform.position.x, transform.position.y + 0.05f, transform.position.z);
            blood.transform.rotation = Quaternion.Euler(-90, 0, 0); 
            Animator bloodAnim = blood.GetComponent<Animator>();
            if (bloodAnim != null) bloodAnim.SetTrigger(bloodSpreadTriggerName);
        }

        if (healthBarSlider != null) healthBarSlider.gameObject.SetActive(false);
        if (soundChannel != null && rabbitHitAndDie != null)
            soundChannel.PlayOneShot(rabbitHitAndDie);

        // Ajanı güvenli kapat
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        if (agent != null) agent.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        MonoBehaviour[] allScripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in allScripts)
        {
            if (script != this) script.enabled = false;
        }

        try { if (gameObject.scene.IsValid()) gameObject.tag = "Lootable"; }
        catch (Exception) { }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            playerInRange = true;
            if (!isDead && healthBarSlider != null) healthBarSlider.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
             playerInRange = false;
             if (healthBarSlider != null) healthBarSlider.gameObject.SetActive(false);
        }
    }
}