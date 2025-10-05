using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    #region ***** Parameters ***********************************
    #region ----- Component -------------------------
    [Header("Component")]
    [SerializeField] private Data_Movement playerData;
    [SerializeField] private CameraTracker playerTracker;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform ledgeCheck;

    [SerializeField] private Rigidbody2D rb;
    #endregion

    #region ----- Input Actions -------------------------
    private PlayerControls playerControls;
    private InputAction action_horizontal;
    private InputAction action_vertical;
    private InputAction action_jump;
    private InputAction action_dash;
    private InputAction action_sprint;
    #endregion

    #region ----- Layers -------------------------
    [Header("Layers")]
    [SerializeField] private LayerMask layersForGrounded;
    [SerializeField] private LayerMask layersForWalled;
    #endregion

    #region ----- Etats -------------------------
    /// <summary>
    /// Vrai si le joueur fait face à droite, faux s'il fait face à gauche.
    /// </summary>
    public bool IsFacingRight { get; private set; } = true;
    /// <summary>
    /// Vrai si le joueur glisse le long d'un mur, faux sinon.
    /// </summary>
    public bool IsWallSliding { get; private set; } = false;
    /// <summary>
    /// Vrai si le joueur effectue un saut mural, faux sinon.
    /// </summary>
    public bool IsWallJumping { get; private set; } = false;
    /// <summary>
    /// Vrai si le joueur est actuellement en train de dasher.
    /// </summary>
    public bool IsDashing { get; private set; } = false;

    private bool canJump = true;
    private bool canDash = true;
    #endregion

    #region ----- Movement -------------------------
    /// <summary>
    /// La valeur d'entrée horizontale.
    /// </summary>
    public float Horizontal { get; private set; }
    /// <summary>
    /// La valeur d'entrée verticale.
    /// </summary>
    public float Vertical { get; private set; }

    private float currentSpeed;
    private float targetSpeed;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private float wallJumpingDirection;
    private float wallJumpingCounter;
    private float wallJumpTimer = 0f;

    private int speedTweenId = -1;
    private int flipTweenId = -1;
    #endregion

    #region ----- Coroutine -------------------------
    private Coroutine currentDashCoroutine;
    #endregion

    #endregion ***** Parameters ***********************************

    #region ***** Methods ***********************************
    protected void Awake()
    {
        playerControls = new PlayerControls();
        ValidateComponents();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    void Start()
    {
        // ----- Input Actions -------------------------
        action_horizontal = playerControls.Movement.Horizontal;
        action_vertical = playerControls.Movement.Vertical;
        action_jump = playerControls.Movement.Jump;
        action_dash = playerControls.Movement.Dash;
        action_sprint = playerControls.Movement.Sprint;
    }

    void Update()
    {
        if(IsDashing) return;

        Horizontal = action_horizontal.ReadValue<float>();
        Vertical = action_vertical.ReadValue<float>();

        // Todo: IsAtLedge pour l'escalade de rebord

        HandleJump();
        HandleDash();
        HandleWallSlide();
        HandleWallJump();
        HandleFlip();
    }

    void FixedUpdate()
    {
        if(IsDashing) return;
        if (IsWallJumping) return;

        WalkAndRun();
    }

    #region +++++ Movement +++++++++++++++++++++++++
    // Gère le mouvement horizontal
    private void WalkAndRun()
    {
        float newTargetSpeed;

        if (!IsGrounded() && !IsWalled())
            {
                newTargetSpeed = currentSpeed;
            }
            else
            {
                newTargetSpeed = action_sprint.IsPressed() && IsGrounded() ? playerData.sprintSpeed : playerData.runSpeed;
            }

        // Si la vitesse cible change, créer une nouvelle transition
        if (Mathf.Abs(newTargetSpeed - targetSpeed) > 0.1f)
        {
            targetSpeed = newTargetSpeed;
            
            // Annuler le tween précédent s'il existe
            if (speedTweenId != -1)
            {
                LeanTween.cancel(speedTweenId);
            }
            
            // Créer une nouvelle transition fluide
            speedTweenId = LeanTween.value(currentSpeed, targetSpeed, playerData.speedTransitionTime)
                .setOnUpdate((float val) => {
                    currentSpeed = val;
                })
                .setEase(LeanTweenType.easeOutQuart)
                .id;
        }
        
        // Appliquer le mouvement avec la vitesse interpolée
        rb.linearVelocity = new Vector2(Horizontal * currentSpeed, rb.linearVelocity.y);
    }

    // Gère le retournement du personnage basé sur la direction du mouvement
    private void HandleFlip()
    {
        if (IsWallJumping) return;
        if (Mathf.Abs(Horizontal) <= 0.1f) return;

        bool shouldFaceRight = Horizontal > 0f;
        if (IsFacingRight == shouldFaceRight) return;

        IsFacingRight = !IsFacingRight;

        // Animation fluide du flip avec LeanTween
        Vector3 currentScale = transform.localScale;
        Vector3 targetScale = new Vector3(
            Mathf.Abs(currentScale.x) * (IsFacingRight ? 1f : -1f),
            currentScale.y,
            currentScale.z
        );

        flipTweenId = LeanTween.scale(gameObject, targetScale, 0.1f)
            .setEase(LeanTweenType.easeOutBack)
            .id;

        // Notification à la caméra
        float rotatorY = IsFacingRight ? 0f : 180f;
        playerTracker?.Turn(rotatorY);
    }

    // Gère la logique de saut incluant le coyote time et le jump buffering
    private void HandleJump()
    {
        if (!canJump) return;

        coyoteTimeCounter = IsGrounded() ? playerData.coyoteTime : coyoteTimeCounter - Time.deltaTime;
        jumpBufferCounter = action_jump.WasPressedThisFrame() ? playerData.jumpBufferTime : jumpBufferCounter - Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, playerData.jumpingPower);
            jumpBufferCounter = 0f;
        }
        if (action_jump.WasReleasedThisFrame() && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            coyoteTimeCounter = 0f;
        }
    }

    #region ----- Wall Slide -------------------------
    private void HandleWallSlide()
    {
        bool onWall = this.IsWalled() && !this.IsGrounded();

        if (!onWall)
        {
            IsWallSliding = false;
            return;
        }

        // Vérifier si le joueur pousse vers le mur
        bool pushingIntoWall = IsPushingIntoWall();

        // Le joueur glisse sur le mur s'il pousse vers le mur OU s'il maintient vers le bas
        if (pushingIntoWall || Vertical < -0.3f)
        {
            IsWallSliding = true;

            // Appliquer la vitesse de glissement
            float targetVelocityY = pushingIntoWall && Vertical >= -0.3f ?
                0f : // Collé au mur sans descendre
                -playerData.wallSlidingSpeed; // Glissement normal

            rb.linearVelocity = new Vector2(rb.linearVelocity.x,
                Mathf.Max(rb.linearVelocity.y, targetVelocityY));
        }
        else
        {
            IsWallSliding = false;
        }
    }

    private bool IsPushingIntoWall()
    {
        if (Mathf.Abs(Horizontal) <= 0.3f) return false;

        // Vérifier si l'input horizontal va dans la direction du mur
        bool movingRight = Horizontal > 0f;
        bool movingLeft = Horizontal < 0f;

        // Déterminer de quel côté est le mur en vérifiant les positions
        Vector2 wallCheckDirection = wallCheck.position - transform.position;
        bool wallOnRight = wallCheckDirection.x > 0f;

        return (movingRight && wallOnRight) || (movingLeft && !wallOnRight);
    }
    #endregion

    #region ----- Wall Jump -------------------------
    // Gère la logique de saut mural
    private void HandleWallJump()
    {
        if (IsWallJumping)
        {
            wallJumpTimer -= Time.deltaTime;
            if (wallJumpTimer <= 0f)
            {
                IsWallJumping = false;
            }
        }

        if (IsWallSliding)
        {
            wallJumpingDirection = GetWallJumpDirection();
            wallJumpingCounter = playerData.wallJumpingTime;
        }
        else
        {
            wallJumpingCounter -= Time.deltaTime;
        }

        if (action_jump.WasPressedThisFrame() && wallJumpingCounter > 0f)
        {
            PerformWallJump();
        }
    }

    // Détermine la direction pour sauter loin du mur
    private float GetWallJumpDirection()
    {
        Vector2 wallDirection = wallCheck.position - transform.position;
        return wallDirection.x > 0f ? -1f : 1f;
    }

    // Exécute le saut mural
    private void PerformWallJump()
    {
        IsWallJumping = true;
        wallJumpTimer = playerData.wallJumpingDuration;

        Vector2 jumpVelocity = new Vector2(
            wallJumpingDirection * playerData.wallJumpingPower.x,
            playerData.wallJumpingPower.y
        );
        rb.linearVelocity = jumpVelocity;

        wallJumpingCounter = 0f;

        HandleWallJumpFlip();
    }

    // Retourne le personnage si nécessaire après un saut mural
    private void HandleWallJumpFlip()
    {
        bool shouldFlip = (wallJumpingDirection > 0f && !IsFacingRight) ||
                        (wallJumpingDirection < 0f && IsFacingRight);

        if (shouldFlip)
        {
            IsFacingRight = !IsFacingRight;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (IsFacingRight ? 1f : -1f);
            transform.localScale = scale;

            playerTracker?.Turn(IsFacingRight ? 0f : 180f);
        }
    }
    #endregion

    #region ----- Dash -------------------------
    private void HandleDash()
    {
        if (action_dash.WasPressedThisFrame() && canDash && !IsDashing)
        {
            // Vérifications supplémentaires
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is null, cannot dash");
                return;
            }
            
            // Arrêter le dash précédent si il existe encore
            if (currentDashCoroutine != null)
            {
                StopCoroutine(currentDashCoroutine);
            }
            
            currentDashCoroutine = StartCoroutine(Coroutine_Dashing());
        }
    }

    private IEnumerator Coroutine_Dashing()
    {
        // Sécurité - éviter les dash multiples
        if (IsDashing) yield break;

        canDash = false;
        IsDashing = true;

        float dashDirection = GetDashDirection();

        // Sauvegarder l'état physique original
        float originalGravity = rb.gravityScale;
        float originalDrag = rb.linearDamping;

        // Configuration pour le dash
        rb.gravityScale = 0f;
        rb.linearDamping = 0f;

        // Animation du dash avec LeanTween pour un effet plus smooth
        Vector2 startVelocity = rb.linearVelocity;
        Vector2 dashVelocity = new Vector2(dashDirection * playerData.dashingPower, 0f);

        // Transition rapide vers la vitesse de dash
        LeanTween.value(gameObject, startVelocity.x, dashVelocity.x, 0.05f)
            .setOnUpdate((float val) => {
                rb.linearVelocity = new Vector2(val, 0f);
            })
            .setEase(LeanTweenType.easeOutQuart);
        
        // Attendre la durée du dash
        yield return new WaitForSeconds(playerData.dashingTime);

        // Transition douce pour ralentir
        LeanTween.value(gameObject, rb.linearVelocity.x, 0f, 0.1f)
            .setOnUpdate((float val) => {
                rb.linearVelocity = new Vector2(val, rb.linearVelocity.y);
            })
            .setEase(LeanTweenType.easeOutCubic);

        // Restaurer la physique
        rb.gravityScale = originalGravity;
        rb.linearDamping = originalDrag;
        IsDashing = false;

        // Cooldown
        yield return new WaitForSeconds(playerData.dashingCooldown);
        // Réactiver la capacité de dash seulement si on est au sol (optionnel)
        yield return new WaitUntil(() => IsGrounded());
        
        canDash = true;
        currentDashCoroutine = null;
    }

    private float GetDashDirection()
    {
        // Priorité à l'input horizontal si présent
        if (Mathf.Abs(Horizontal) > 0.1f) return Mathf.Sign(Horizontal);
        // Sinon, dash dans la direction où regarde le personnage
        return IsFacingRight ? 1f : -1f;
    }

    #endregion

    #region ----- Roll -------------------------
    private void HandleRoll()
    {
        // Placeholder pour la fonctionnalité de roulade
    }
    #endregion

    #endregion +++++ Movement +++++++++++++++++++++++++

    #region ----- Physics Checks -------------------------
    /// <summary>
    /// Vérifie si le joueur est au sol.
    /// </summary>
    public bool IsGrounded()
    {
        if (groundCheck == null || playerData == null) return false;
        return Physics2D.OverlapCircle(groundCheck.position, playerData.groundCheckSize, layersForGrounded);
    }
    /// <summary>
    /// Vérifie si le joueur est contre un mur.
    /// </summary>
    public bool IsWalled()
    {
        if (wallCheck == null || playerData == null) return false;
        return Physics2D.OverlapCircle(wallCheck.position, playerData.wallCheckSize, layersForWalled);
    }
    /// <summary>
    /// Vérifie si le joueur est à un rebord.
    /// </summary>
    public bool IsAtLedge()
    {
        if (ledgeCheck == null || playerData == null) return false;
        if (!IsWalled() || IsGrounded()) return false;

        // Vérifier s'il n'y a PAS de mur au-dessus (= ledge)
        Vector3 upperPosition = wallCheck.position + Vector3.up * playerData.ledgeDetectionOffset;
        bool hasWallAbove = Physics2D.OverlapCircle(upperPosition, playerData.wallCheckSize, layersForWalled);

        return !hasWallAbove;
    }
    #endregion

    #region ----- Validation -------------------------
    // Valide que tous les composants requis sont assignés
    private void ValidateComponents()
    {
        if (rb == null)
            Debug.LogError($"Rigidbody2D manquant sur {gameObject.name}");

        if (playerData == null)
            Debug.LogError($"Data_Movement manquant sur {gameObject.name}");

        if (groundCheck == null)
            Debug.LogError($"GroundCheck Transform manquant sur {gameObject.name}");
    }
    #endregion

    #region ----- Gizmos -------------------------
    private void OnDrawGizmosSelected()
    {
        if (playerData == null) return;

        // Ground Check
        if (groundCheck != null)
        {
            Gizmos.color = IsGrounded() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, playerData.groundCheckSize);
            Gizmos.color = Color.white;
#if UNITY_EDITOR
            UnityEditor.Handles.Label(groundCheck.position + Vector3.down * 0.3f, "Ground");
#endif
        }

        // Wall Check
        if (wallCheck != null)
        {
            Gizmos.color = IsWalled() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(wallCheck.position, playerData.wallCheckSize);
            Gizmos.color = Color.white;
#if UNITY_EDITOR
            UnityEditor.Handles.Label(wallCheck.position + Vector3.right * 0.1f, "Wall");
#endif
        }

        // Ledge Check - sphere existante
        if (ledgeCheck != null)
        {
            Gizmos.color = IsAtLedge() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(ledgeCheck.position, playerData.ledgeCheckSize);
            Gizmos.color = Color.white;
#if UNITY_EDITOR
            UnityEditor.Handles.Label(ledgeCheck.position + Vector3.right * 0.1f, "Ledge");
#endif

            Vector3 upperPosition = wallCheck.position + Vector3.up * playerData.ledgeDetectionOffset;
            Gizmos.color = IsAtLedge() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(upperPosition, playerData.ledgeCheckSize);
            Gizmos.color = Color.white;
#if UNITY_EDITOR
            UnityEditor.Handles.Label(upperPosition + Vector3.right * 0.1f, "Ledge Top");
#endif
        }
    }
    #endregion

    #endregion ***** Methods ***********************************
}