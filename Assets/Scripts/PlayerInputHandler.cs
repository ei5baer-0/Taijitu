using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float dashSpeed = 20f;
    public float dashDuration = 0.1f;
    public float dashCooldown = 1f;

    private float horizontal;
    private float speed = 8f;
    public bool isFacingRight = true;
    public bool isDashing = false;
    private float dashTimer = 0f;
    private float dashCooldownTimer = 0f;

    public LifeManager lifeManager;
    private bool isHurt = false;

    public Animator animator;

    void Start()
    {

    }

    void Update()
    {
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (!isDashing && !isHurt)
        {
            if (horizontal != 0)
            {
                if (isFacingRight)
                {
                    if (animator.HasState(0, Animator.StringToHash("Hang_Run_Right")))
                    {
                        animator.Play("Hang_Run_Right", 0);
                    }
                    if (animator.HasState(0, Animator.StringToHash("Xu_Run_Right")))
                    {
                        animator.Play("Xu_Run_Right", 0);
                    }
                }
                else
                {
                    if (animator.HasState(0, Animator.StringToHash("Hang_Run_Left")))
                    {
                        animator.Play("Hang_Run_Left", 0);
                    }
                    if (animator.HasState(0, Animator.StringToHash("Xu_Run_Left")))
                    {
                        animator.Play("Xu_Run_Left", 0);
                    }
                }
            }
            else
            {
                if (isFacingRight)
                {
                    if (animator.HasState(0, Animator.StringToHash("Hang_Idle_Right")))
                    {
                        animator.Play("Hang_Idle_Right", 0);
                    }
                    if (animator.HasState(0, Animator.StringToHash("Xu_Idle_Right")))
                    {
                        animator.Play("Xu_Idle_Right", 0);
                    }
                }
                else
                {
                    if (animator.HasState(0, Animator.StringToHash("Hang_Idle_Left")))
                    {
                        animator.Play("Hang_Idle_Left", 0);
                    }
                    if (animator.HasState(0, Animator.StringToHash("Xu_Idle_Left")))
                    {
                        animator.Play("Xu_Idle_Left", 0);
                    }
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isDashing)
        {
            rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);

            if ((isFacingRight && horizontal < 0) || (!isFacingRight && horizontal > 0))
            {
                Flip();
            }
        }
    }

    public void Dash(InputAction.CallbackContext context)
    {
        if (context.performed && dashCooldownTimer <= 0f)
        {
            StartCoroutine(DoDash());
        }
    }
    
    IEnumerator DoDash()
    {
        isDashing = true;
        dashTimer = dashDuration;

        rb.velocity = new Vector2((isFacingRight ? 1 : -1) * dashSpeed, rb.velocity.y);

        if (isFacingRight)
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Dash_Right")))
            {
                animator.Play("Hang_Dash_Right", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Dash_Right")))
            {
                animator.Play("Xu_Dash_Right", 0);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Dash_Left")))
            {
                animator.Play("Hang_Dash_Left", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Dash_Left")))
            {
                animator.Play("Xu_Dash_Left", 0);
            }
        }

        while (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            yield return null;
        }

        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
        isDashing = false;

        dashCooldownTimer = dashCooldown;
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
    }

    public void PlayHurtAnimation()
    {
        if (!isHurt && isFacingRight)
        {
            isHurt = true;
            string animationName = isFacingRight ?
                (gameObject.name.Contains("Hang") ? "Hang_Hurt_Right" : "Xu_Hurt_Right") :
                (gameObject.name.Contains("Xu") ? "Hang_Hurt_Right" : "Xu_Hurt_Right");

            if (animator.HasState(0, Animator.StringToHash(animationName)))
            {
                animator.Play(animationName, 0);
            }

            StartCoroutine(ResetHurtState());
        }

        else if (!isHurt && !isFacingRight)
        {
            isHurt = true;
            string animationName = !isFacingRight ?
                (gameObject.name.Contains("Hang") ? "Hang_Hurt_Left" : "Xu_Hurt_Left") :
                (gameObject.name.Contains("Xu") ? "Hang_Hurt_Left" : "Xu_Hurt_Left");

            if (animator.HasState(0, Animator.StringToHash(animationName)))
            {
                animator.Play(animationName, 0);
            }

            StartCoroutine(ResetHurtState());
        }
    }

    private IEnumerator ResetHurtState()
    {
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        isHurt = false;
    }
}