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
    public bool isAttacking = false;
    private float dashTimer = 0f;
    private float dashCooldownTimer = 0f;

    public LifeManager lifeManager;
    private bool isHurt = false;
    private bool isDead = false;

    public UltManager ultManager;

    public Animator animator;

    void Update()
    {
        if (isDead || isAttacking) return;

        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (!isDashing && !isHurt && !isAttacking)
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
        if (isDead || isAttacking) return;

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
        if (isDead || isAttacking) return;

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
        if (isDead || isAttacking) return;

        horizontal = context.ReadValue<Vector2>().x;
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (isDead || isDashing) return;

        if (context.started)
        {
            if (currentAttackCoroutine != null)
            {
                StopCoroutine(currentAttackCoroutine);
            }

            currentAttackCoroutine = StartCoroutine(DoAttack());
        }
    }

    private Coroutine currentAttackCoroutine;
    private int attackCounter = 0;

    IEnumerator DoAttack()
    {
        if (currentAttackCoroutine != null)
        {
            StopCoroutine(currentAttackCoroutine);
        }

        isAttacking = true;

        string attackAnimation = (attackCounter % 2 == 0) ? "Attack1" : "Attack2";
        attackCounter++;

        if (isFacingRight)
        {
            if (animator.HasState(0, Animator.StringToHash($"Hang_{attackAnimation}_Right")))
            {
                animator.Play($"Hang_{attackAnimation}_Right", 0, 0f);
            }
            if (animator.HasState(0, Animator.StringToHash($"Xu_{attackAnimation}_Right")))
            {
                animator.Play($"Xu_{attackAnimation}_Right", 0, 0f);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash($"Hang_{attackAnimation}_Left")))
            {
                animator.Play($"Hang_{attackAnimation}_Left", 0, 0f);
            }
            if (animator.HasState(0, Animator.StringToHash($"Xu_{attackAnimation}_Left")))
            {
                animator.Play($"Xu_{attackAnimation}_Left", 0, 0f);
            }
        }

        yield return new WaitForSeconds(0.5f);

        isAttacking = false;
        currentAttackCoroutine = null;
    }

    public void Ult(InputAction.CallbackContext context)
    {
        if (isDead || isDashing) return;

        if (context.started)
        {
            StartCoroutine(DoUlt());
        }
    }

    IEnumerator DoUlt()
    {
        if (ultManager.currentUltIndex != 0) yield break;

        isAttacking = true;

        if (isFacingRight)
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Ult_Right")))
            {
                animator.Play("Hang_Ult_Right", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Ult_Right")))
            {
                animator.Play("Xu_Ult_Right", 0);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Ult_Left")))
            {
                animator.Play("Hang_Ult_Left", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Ult_Left")))
            {
                animator.Play("Xu_Ult_Left", 0);
            }
        }

        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    public void PlayHurtAnimation()
    {
        if (!isHurt)
        {
            StopCoroutine(nameof(PlayDelayedHurtAnimation));
            StartCoroutine(PlayDelayedHurtAnimation());
        }
    }

    private IEnumerator PlayDelayedHurtAnimation()
    {
        isHurt = true;

        // Warte für eine kurze Zeit (z.B. 0.25 Sekunden)
        yield return new WaitForSeconds(0.25f);

        if (isFacingRight)
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Hurt_Right")))
            {
                animator.Play("Hang_Hurt_Right", 0, 0f);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Hurt_Right")))
            {
                animator.Play("Xu_Hurt_Right", 0, 0f);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Hurt_Left")))
            {
                animator.Play("Hang_Hurt_Left", 0, 0f);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Hurt_Left")))
            {
                animator.Play("Xu_Hurt_Left", 0, 0f);
            }
        }

        // Warte für die Dauer der Hurt-Animation
        yield return new WaitForSeconds(1f);

        isHurt = false;
    }

    public void PlayDeathAnimation()
    {
        isDead = true;
        StopAllCoroutines();

        if (isFacingRight)
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Death_Right")))
            {
                animator.Play("Hang_Death_Right", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Death_Right")))
            {
                animator.Play("Xu_Death_Right", 0);
            }
        }
        else if (!isFacingRight)
        {
            if (animator.HasState(0, Animator.StringToHash("Hang_Death_Left")))
            {
                animator.Play("Hang_Death_Left", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("Xu_Death_Left")))
            {
                animator.Play("Xu_Death_Left", 0);
            }
        }

        rb.velocity = Vector2.zero;
    }
}