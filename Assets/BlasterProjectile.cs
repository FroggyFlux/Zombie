using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlasterProjectile : MonoBehaviour
{
    public GameObject impactVFX;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Untagged") || other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            GameObject impact = Instantiate(impactVFX, other.gameObject.transform.position, other.gameObject.transform.rotation);
            Destroy(impact);

            EnemyHealthSystem enemyHealth = other.gameObject.GetComponent<EnemyHealthSystem>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(Random.Range(FindObjectOfType<PlayerShoot>().damage.x, FindObjectOfType<PlayerShoot>().damage.y));
            }
        }
    }
}
