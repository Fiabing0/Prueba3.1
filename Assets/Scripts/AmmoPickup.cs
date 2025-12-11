using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Configuración de Munición")]
    [Tooltip("Cantidad de balas que se añaden a la reserva")]
    public int ammoAmount = 30;

    [Tooltip("Efecto visual al recoger (ej: partículas)")]
    public GameObject pickupEffect;

    [Header("Configuración de Animación")]
    [Tooltip("Velocidad de giro")]
    public float rotationSpeed = 50f;
    
    [Tooltip("Qué tan alto sube y baja")]
    public float floatAmplitude = 0.2f;
    
    [Tooltip("Velocidad del sube y baja")]
    public float floatFrequency = 1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            WeaponController weapon = other.GetComponentInChildren<WeaponController>();

            if (weapon != null)
            {
                weapon.AddAmmo(ammoAmount);
                
                if (pickupEffect != null)
                {
                    Instantiate(pickupEffect, transform.position, Quaternion.identity);
                }

                Destroy(gameObject); 
            }
        }
    }
}