using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("Input")]
    public PlayerInput playerInput;
    [SerializeField] private InputAction shootAction;

    [Header("Animator")]
    public Animator animator;

    [Header("Shoot")]
    public Transform firePoint;
    public GameObject bulletTrailPrefab;
    public float fireRate = 2f;
    float nextTimeToFire;
    public float bulletSpeed;

    public float numberOfRays = 5f;
    public float raySpacing = 0.5f;

    public Vector2 healthLoss = new Vector2(3, 6);
    public Vector2 damage = new Vector2(5, 10);

    public float shootingRange = 50f;
    public LayerMask targetLayer;

    [Header("Muzzle Flash")]
    public GameObject muzzleFlashPrefab;

    [Header("Audio")]
    public AudioClip fireClip;
    public AudioSource playerSource;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        shootAction = playerInput.actions["Shoot"];

        playerSource = GetComponent<AudioSource>();
        animator = GetComponentInChildren<Animator>();
    }

    void OnEnable()
    {
        shootAction.Enable();
    }

    void OnDisable()
    {
        shootAction.Disable();
    }

    void Update()
    {
        Shoot();
    }

    void Shoot()
    {

        if (shootAction.IsPressed() && Time.time >= nextTimeToFire)
        {
            StartCoroutine(ShootRoutine());
        }

        
    }

    IEnumerator ShootRoutine()
    {
        animator.SetTrigger("Shoot");

        GetComponent<Health>().health -= Random.Range(healthLoss.x, healthLoss.y);

        if (playerSource != null)
        {
            playerSource.pitch = Random.Range(0.9f, 1.1f);
            playerSource.PlayOneShot(fireClip);
        }

        nextTimeToFire = Time.time + (1 / fireRate);
        muzzleFlashPrefab.GetComponent<ParticleSystem>().Play();    
        GameObject bulletTrail = Instantiate(bulletTrailPrefab, firePoint.position, firePoint.rotation);
        Rigidbody bulletRb = bulletTrail.GetComponent<Rigidbody>();
        bulletRb.velocity = transform.forward * bulletSpeed;
        yield return new WaitForSeconds(1f);
        Destroy(bulletTrail);
    }


}
