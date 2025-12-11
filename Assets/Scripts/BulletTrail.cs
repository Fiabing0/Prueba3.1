using UnityEngine;

public class BulletTrail : MonoBehaviour
{
    [Header("Configuración de Bala")]
    [SerializeField] private float speed = 200f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private bool usesGravity = false;

    [Header("Efectos Visuales")]
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private GameObject impactEffectPrefab;

    private Vector3 targetPosition;
    private float traveledDistance = 0f;
    private float totalDistance;
    private bool hasTarget = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector3 startPos, Vector3 targetPos)
    {
        transform.position = startPos;
        targetPosition = targetPos;
        totalDistance = Vector3.Distance(startPos, targetPos);
        hasTarget = true;

        transform.LookAt(targetPosition);
    }

    void Update()
    {
        if (!hasTarget) return;

        float step = speed * Time.deltaTime;
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);
        traveledDistance += step;

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f || traveledDistance >= totalDistance)
        {
            if (impactEffectPrefab != null)
            {
                GameObject impact = Instantiate(impactEffectPrefab, targetPosition, Quaternion.identity);
                Destroy(impact, 2f);
            }

            Destroy(gameObject);
        }
    }

    void OnDrawGizmos()
    {
        if (hasTarget)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, targetPosition);
        }
    }
}
