using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [Header("Crosshair Settings")]
    [SerializeField] private Image crosshairImage;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color enemyColor = Color.red;
    [SerializeField] private float detectionRange = 100f;

    [Header("Dynamic Crosshair")]
    [SerializeField] private bool dynamicSize = true;
    [SerializeField] private float normalSize = 1f;
    [SerializeField] private float shootingSize = 1.5f;
    [SerializeField] private float sizeRecoverySpeed = 5f;

    private Camera mainCamera;
    private float currentSize;

    void Start()
    {
        mainCamera = Camera.main;
        currentSize = normalSize;
        
        if (crosshairImage != null)
        {
            crosshairImage.color = normalColor;
        }
    }

    void Update()
    {
        CheckForEnemy();
        
        if (dynamicSize)
        {
            UpdateSize();
        }
    }

    void CheckForEnemy()
    {
        if (mainCamera == null || crosshairImage == null)
            return;

        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, detectionRange))
        {
            if (hit.transform.GetComponent<Enemy>() != null)
            {
                crosshairImage.color = enemyColor;
                return;
            }
        }

        crosshairImage.color = normalColor;
    }

    void UpdateSize()
    {
        if (crosshairImage == null)
            return;

        if (Input.GetButton("Fire1"))
        {
            currentSize = shootingSize;
        }
        else
        {
            currentSize = Mathf.Lerp(currentSize, normalSize, Time.deltaTime * sizeRecoverySpeed);
        }

        crosshairImage.transform.localScale = Vector3.one * currentSize;
    }
}
