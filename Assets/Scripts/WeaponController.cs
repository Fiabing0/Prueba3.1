using UnityEngine;
using UnityEngine.UI;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] private int maxAmmo = 30;
    [SerializeField] private int reserveAmmo = 120;
    [SerializeField] private int maxReserveAmmo = 300;
    [SerializeField] private float reloadTime = 2f;

    [Header("Weapon Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject impactEffect;
    [SerializeField] private GameObject bulletTrailPrefab; 
    [SerializeField] private Transform firePoint;

    [Header("Recoil")]
    [SerializeField] private float recoilAmount = 2f;
    [SerializeField] private float recoilRecoverySpeed = 5f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip reloadSound;

    private int currentAmmo;
    private float nextTimeToFire = 0f;
    private bool isReloading = false;
    private Camera fpsCam;
    private UIManager uiManager;

    void Start()
    {
        currentAmmo = maxAmmo;
        
        fpsCam = GetComponentInParent<Camera>();
        if (fpsCam == null) fpsCam = Camera.main;

        uiManager = FindFirstObjectByType<UIManager>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        UpdateAmmoUI();
    }

    void Update()
    {
        if (isReloading)
            return;

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo && reserveAmmo > 0)
        {
            StartReload();
            return;
        }

        if (currentAmmo <= 0 && reserveAmmo > 0)
        {
            StartReload();
            return;
        }

        if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        if (currentAmmo <= 0)
            return;

        currentAmmo--;
        UpdateAmmoUI();

        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (audioSource != null && shootSound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f); 
            audioSource.PlayOneShot(shootSound);
        }

        RaycastHit hit;
        Vector3 origin = (fpsCam != null) ? fpsCam.transform.position : transform.position;
        Vector3 direction = (fpsCam != null) ? fpsCam.transform.forward : transform.forward;

        Vector3 targetPoint; 

        if (Physics.Raycast(origin, direction, out hit, range))
        {
            Enemy enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            if (impactEffect != null)
            {
                GameObject impact = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 1f);
            }

            targetPoint = hit.point;
        }
        else
        {
            targetPoint = origin + direction * range;
        }

        if (bulletTrailPrefab != null && firePoint != null)
        {
            GameObject visualBullet = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity);
            
            BulletTrail bulletScript = visualBullet.GetComponent<BulletTrail>();
            if (bulletScript != null)
            {
                bulletScript.Initialize(firePoint.position, targetPoint);
            }
        }
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;

        if (reserveAmmo > maxReserveAmmo)
        {
            reserveAmmo = maxReserveAmmo;
        }

        UpdateAmmoUI();
        Debug.Log("Munición recogida: " + amount + " | Total: " + reserveAmmo);
    }

    void StartReload()
    {
        isReloading = true;

        if (audioSource != null && reloadSound != null)
        {
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(reloadSound);
        }

        Invoke(nameof(FinishReload), reloadTime);
    }

    void FinishReload()
    {
        int ammoToReload = maxAmmo - currentAmmo;
        
        if (reserveAmmo >= ammoToReload)
        {
            currentAmmo = maxAmmo;
            reserveAmmo -= ammoToReload;
        }
        else
        {
            currentAmmo += reserveAmmo;
            reserveAmmo = 0;
        }

        isReloading = false;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (uiManager != null)
        {
            uiManager.UpdateAmmo(currentAmmo, reserveAmmo);
        }
    }
}