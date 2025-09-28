using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    public float maxHealth;
    public float health;

    public Animator animator;

    [Header("Flash")]
    [SerializeField] private float flashDuration = 0.2f;
    [SerializeField] private Material flashMaterial;
    private Material[][] originalMaterials;
    private Renderer[] renderers;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        health = maxHealth;

        renderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].materials;
        }

    }

    void Update()
    {
     
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        animator.SetTrigger("Hit");
        StartCoroutine(FlashRoutine());

        if (health <= 0)
        {
            health = 0;
            Die();
        }
    }

    private IEnumerator FlashRoutine()
    {
        foreach (Renderer rend in renderers)
        {
            Material[] mats = new Material[rend.materials.Length];
            for (int i = 0; i < mats.Length; i++)
                mats[i] = flashMaterial;

            rend.materials = mats;
        }
        yield return new WaitForSeconds(flashDuration);
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].materials = originalMaterials[i];
        }
    }

    void Die()
    {
        animator.SetTrigger("Die");
        Destroy(gameObject, 1f);
    }


}
