using UnityEngine;

[CreateAssetMenu(fileName = "Data_Movement", menuName = "Datas/Movement")]
public class Data_Movement : ScriptableObject
{
    [Header("Movement")]
    public float runSpeed;
    public float sprintSpeed;

    [Header("Transitions Settings")]
    public float speedTransitionTime;

    [Header("Jump")]
    public float jumpingPower;
    public float coyoteTime;
    public float jumpBufferTime;

    [Header("Fall")]
    public float maxFall;

    [Header("Dash")]
    public float dashingPower;
    public float dashingTime;
    public float dashingCooldown;

    [Header("Ground Interactions")]
    public float groundCheckSize;

    [Header("Wall Interactions")]
    public float wallCheckSize;
    public float wallSlidingSpeed;

    [Header("Wall Jumping")]
    public float wallJumpingTime;
    public float wallJumpingDuration;
    public Vector2 wallJumpingPower;

    [Header("Ledge Detection")]
    public float ledgeCheckSize;
    [Range(0.5f, 2f)]
    public float ledgeDetectionOffset = 1f;
}
