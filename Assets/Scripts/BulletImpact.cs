using UnityEngine;

public class BulletImpact : MonoBehaviour
{
    [Header("Impact Settings")]
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private bool fadeOut = true;
    [SerializeField] private float fadeSpeed = 1f;

    private ParticleSystem particles;
    private float timer = 0f;

    void Start()
    {
        particles = GetComponent<ParticleSystem>();
        
        if (particles != null)
        {
            particles.Play();
        }

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (fadeOut)
        {
            timer += Time.deltaTime * fadeSpeed;
        }
    }
}
