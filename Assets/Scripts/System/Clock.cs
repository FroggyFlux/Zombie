using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clock : MonoBehaviour
{
    public float rotateSpeed;
    public Vector2 timeAdd = new Vector2(5f, 11f);
    ClockSystem clockSystem;

    void Start()
    {
        clockSystem = FindObjectOfType<ClockSystem>();
    }


    void Update()
    {
        transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y + rotateSpeed, transform.localEulerAngles.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            clockSystem.remainingTime += Random.Range(timeAdd.x, timeAdd.y);
            Destroy(gameObject);
        }
    }

   
}
