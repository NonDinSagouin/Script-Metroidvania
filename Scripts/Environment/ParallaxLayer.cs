using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax Settings")]
    public bool IsCentered { private get; set; } = false;
    public float MinLimit { private get; set; }
    public float MaxLimit { private get; set; }
    public bool disableInfiniteScrolling = false;

    private float startPosition;
    private float length;
    private float distance;
    private float movement;

    private Transform cameraTransform;
    private Vector3 newPosition;

    void Start()
    {
        startPosition = transform.position.x;

        if (!TryGetComponent<SpriteRenderer>(out var spriteRenderer))
        {
            Debug.LogWarning($"SpriteRenderer missing on {gameObject.name}. Length will be set to 0.", this);
            length = 0f;
        }
        else
        {
            length = spriteRenderer.bounds.size.x;
        }
    }

    private void OnValidate()
    {
        // Validation des limites
        if (MinLimit > MaxLimit)
        {
            Debug.LogWarning($"MinLimit ({MinLimit}) should be less than MaxLimit ({MaxLimit})", this);
        }
    }

    public void UpdateParallax(Transform camTransform, float parallaxEffect)
    {
        if (camTransform == null)
        {
            Debug.LogError("Camera transform is null in UpdateParallax", this);
            return;
        }

        cameraTransform = camTransform;
        float cameraX = cameraTransform.position.x;

        if (IsCentered)
        {
            float relativePosition = cameraX - startPosition;
            distance = relativePosition * parallaxEffect;
            movement = relativePosition * (1 - parallaxEffect);
        }
        else
        {
            distance = cameraX * parallaxEffect;
            movement = cameraX * (1 - parallaxEffect);
        }

        float newPositionX = Mathf.Clamp(startPosition + distance, startPosition + MinLimit, startPosition + MaxLimit);

        // Réutilisation de Vector3 pour éviter les allocations
        newPosition.Set(newPositionX, transform.position.y, transform.position.z);
        transform.position = newPosition;
    }

    public void HandleInfinite()
    {
        if (disableInfiniteScrolling || length <= 0) return;

        if (movement > startPosition + length)
        {
            startPosition += length;
        }
        else if (movement < startPosition - length)
        {
            startPosition -= length;
        }
    }
}