using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animation : MonoBehaviour
{
    #region ----- Component -------------------------
    [Header("Component")]
    [SerializeField] private Animator animator;
    [SerializeField] private Movement movement;
    
    [SerializeField] private Rigidbody2D rb;
    #endregion

    private bool animWallHold = false;

    void Awake()
    {
        ValidateComponents();
    }

    void Start()
    {
        if (animator == null)
            Debug.LogError("Animator n'est pas assigné dans le script Animation.");
        if (movement == null)
            Debug.LogError("Movement n'est pas assigné dans le script Animation.");
    }

    void Update()
    {
        Vector3 velocity = rb.linearVelocity;

        animator.SetFloat("velocity_y", velocity.y);
        animator.SetFloat("abs_velocity_x", Mathf.Abs(velocity.x));
        animator.SetFloat("abs_horizontal", Mathf.Abs(movement.Horizontal));
        animator.SetFloat("abs_vertical", Mathf.Abs(movement.Vertical));

        animator.SetBool("isGrounded", movement.IsGrounded());
        animator.SetBool("isDashing", movement.IsDashing);
        animator.SetBool("isWallSliding", movement.IsWallSliding);

        HandleDash();
        HandleOnWall();
    }

    private void HandleDash()
    {
        if (!movement.IsDashing) return;
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Dash")) return;

        animator.Play("Dash", -1, 0f);
        return;
    }

    private void HandleOnWall()
    {
        if (!movement.IsWallSliding)
        {
            animWallHold = false;
            return;
        }

        if (!animWallHold)
        {
            animWallHold = true;
            animator.Play("WallHold", -1, 0f);
        }
    }

    #region ----- Validation -------------------------
    // Valide que tous les composants requis sont assignés
    private void ValidateComponents()
    {
        if (rb == null)
            Debug.LogError($"Rigidbody2D manquant sur {gameObject.name}");

        if (animator == null)
            Debug.LogError($"Animator manquant sur {gameObject.name}");

        if (movement == null)
            Debug.LogError($"Movement manquant sur {gameObject.name}");
    }
    #endregion
}