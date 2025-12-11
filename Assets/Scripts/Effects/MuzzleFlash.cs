using UnityEngine;

public class MuzzleFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private Light flashLight;
    [SerializeField] private float flashDuration = 0.05f;
    [SerializeField] private float flashIntensity = 5f;

    private float flashTimer = 0f;

    void Start()
    {
        if (flashLight != null)
        {
            flashLight.intensity = 0f;
            flashLight.enabled = false;
        }
    }

    void Update()
    {
        // Turn off flash after duration
        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;
            
            if (flashTimer <= 0 && flashLight != null)
            {
                flashLight.enabled = false;
            }
        }
    }

    public void Flash()
    {
        if (flashLight != null)
        {
            flashLight.intensity = flashIntensity;
            flashLight.enabled = true;
            flashTimer = flashDuration;
        }
    }
}
