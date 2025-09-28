using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodData : MonoBehaviour
{
    public float healthToAdd;
    public float rotationSpeed;

    void Start()
    {
        
    }


    void Update()
    {
        transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y + rotationSpeed, transform.localEulerAngles.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            healthToAdd = Random.Range(5, 10);
            other.gameObject.GetComponent<Health>().health += healthToAdd;
            Destroy(gameObject);
        }
    }
}
