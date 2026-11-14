using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigid;
    [SerializeField] private LayerMask ground;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpPower;
    [SerializeField] private float minAngle = 45f;
    [SerializeField] private float maxAngle = 135f;
    [SerializeField] private float coyote = 0.1f;
    private ContactFilter2D filter;
    private Vector2 moveInput;
    private float lastGroundTime = float.NegativeInfinity;
    private bool isGround;
    public event Action<bool> Grounded;

    private void Awake()
    {
        filter = default;
        filter.useTriggers = false;
        filter.SetLayerMask(ground);
        filter.SetNormalAngle(minAngle, maxAngle);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!CanJump || context.canceled) return;
        rigid.AddForce(new Vector2(0f, jumpPower), ForceMode2D.Impulse);
        ConsumeGrounded();
    }

    private void FixedUpdate()
    {
        rigid.linearVelocity = new Vector2(moveInput.x * moveSpeed, rigid.linearVelocity.y);

        bool grounded = rigid.IsTouching(filter);

        if (grounded) lastGroundTime = Time.time;
        if (grounded == isGround) return;

        isGround = grounded;
        Grounded?.Invoke(grounded);
    }

    public bool CanJump => Time.time - lastGroundTime <= coyote;

    public void ConsumeGrounded() => lastGroundTime = float.NegativeInfinity;
}
