using UnityEngine;
using UnityEngine.Events;

public class Trigger : MonoBehaviour
{
    // This script is attached to a GameObject with a Collider component set as a trigger.
    [SerializeField] private bool oneShot = false;

    [TagSelector] public string collisionTag;

    [SerializeField] private UnityEvent onTriggerEnter;
    [SerializeField] private UnityEvent onTriggerExit;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        #if UNITY_EDITOR
        SpriteRenderer sp = Load<SpriteRenderer>.From(gameObject);
        sp.enabled = false;
        #endif
    }

    /// <summary>
    /// Sent when another object enters a trigger collider attached to this
    /// object (2D physics only).
    /// </summary>
    /// <param name="other">The other Collider2D involved in this collision.</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!string.IsNullOrEmpty(collisionTag) && !other.CompareTag(collisionTag)) { return; }

        this.onTriggerEnter?.Invoke();

        if(this.oneShot) { Destroy(this.gameObject); }
    }

    /// <summary>
    /// Sent when another object leaves a trigger collider attached to
    /// this object (2D physics only).
    /// </summary>
    /// <param name="other">The other Collider2D involved in this collision.</param>
    void OnTriggerExit2D(Collider2D other)
    {
        if (!string.IsNullOrEmpty(collisionTag) && !other.CompareTag(collisionTag)) { return; }

        this.onTriggerExit?.Invoke();

        if(this.oneShot) { Destroy(this.gameObject); }
    }
}
