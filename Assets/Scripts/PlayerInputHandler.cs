using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb; // Referenz auf den Rigidbody des Spielers
    public float dashSpeed = 20f; // Geschwindigkeit des Dashes
    public float dashDuration = 0.1f; // Dauer des Dashes
    public float dashCooldown = 1f; // Abklingzeit des Dashes

    private float horizontal; // Horizontale Eingabe für die Bewegung
    private float speed = 8f; // Bewegungsgeschwindigkeit des Spielers
    public bool isFacingRight = true; // Gibt an, ob der Spieler nach rechts schaut oder nicht
    public bool isDashing = false; // Gibt an, ob der Spieler gerade dashed
    public bool isAttacking = false; // Gibt an, ob der Spieler gerade angreift
    private float dashTimer = 0f; // Timer für die Dauer des Dashes
    private float dashCooldownTimer = 0f; // Timer für die Abklingzeit des Dashes

    public LifeManager lifeManager;
    private bool isHurt = false; // Gibt an, ob der Spieler verletzt ist
    private bool isDead = false; // Gibt an, ob der Spieler tot ist

    public UltManager ultManager;

    public Animator animator;

    void Update()
    {
        // Wenn der Spieler tot oder am Angreifen ist, wird nichts ausgeführt
        if (isDead || isAttacking) return;

        // Reduziere den Timer für die Dash-Abklingzeit
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // Aktualisiere die Animation basierend auf der horizontalen Eingabe und der Blickrichtung
        if (!isDashing && !isHurt && !isAttacking)
        {
            if (horizontal != 0)
            {
                // Spiele die richtige Laufanimation abhängig von der Blickrichtung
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
                // Spiele die richtige Idle-Animation abhängig von der Blickrichtung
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
        // Wenn der Spieler tot oder am Angreifen ist, wird nichts ausgeführt
        if (isDead || isAttacking) return;

        // Bewege den Spieler horizontal basierend auf der horizontalen Eingabe
        if (!isDashing)
        {
            rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);

            // Drehe den Spieler je nach horizontaler Eingabe und Blickrichtung um
            if ((isFacingRight && horizontal < 0) || (!isFacingRight && horizontal > 0))
            {
                Flip();
            }
        }
    }

    public void Dash(InputAction.CallbackContext context)
    {
        // Wenn der Spieler tot oder am Angreifen ist, wird nichts ausgeführt
        if (isDead || isAttacking) return;

        // Wenn die Dash-Aktion ausgelöst wird und die Abklingzeit abgelaufen ist, starte das Dash
        if (context.performed && dashCooldownTimer <= 0f)
        {
            StartCoroutine(DoDash());
        }
    }

    // Methode, die das Dash ausführt
    IEnumerator DoDash()
    {
        // Setze den Timer für die Dash-Dauer
        isDashing = true;
        dashTimer = dashDuration;

        // Bewege den Spieler basierend auf der Blickrichtung und der Dash-Geschwindigkeit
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

    // Methode, um die Blickrichtung des Spielers umzukehren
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
                StopCoroutine(currentAttackCoroutine); // Stoppt die aktuelle Angriffsroutine, falls vorhanden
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
            StopCoroutine(currentAttackCoroutine); // Stoppt die aktuelle Angriffsroutine, falls vorhanden
        }

        isAttacking = true;

        // Bestimme die Angriffsanimation basierend auf attackCounter
        string attackAnimation = (attackCounter % 2 == 0) ? "Attack1" : "Attack2";
        attackCounter++;

        // Spiele die entsprechende Angriffsanimation abhängig von der Blickrichtung
        if (isFacingRight)
        {
            // Überprüfe und spiele die richtige Animation für Hang und Xu ab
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

        yield return new WaitForSeconds(0.5f); // Wartezeit nach dem Angriff

        isAttacking = false; // Beende den Angriffsmodus
        currentAttackCoroutine = null; // Setze die aktuelle Angriffsroutine auf null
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
        if (ultManager.currentUltIndex != 0) yield break; // Beende die Methode, wenn der Ult nicht verfügbar ist

        isAttacking = true; // Der Spieler befindet sich im Angriffsmodus

        // Spiele die Ult-Animation basierend auf der Blickrichtung ab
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

        yield return new WaitForSeconds(0.5f); // Wartezeit nach der Ult
        isAttacking = false; // Beende den Angriffsmodus
    }

    public void PlayHurtAnimation()
    {
        if (!isHurt)
        { 
            StopCoroutine(nameof(PlayDelayedHurtAnimation)); // Stoppe die verzögerte Verletzungsanimation
            StartCoroutine(PlayDelayedHurtAnimation()); // Starte die Verletzungsanimation
        }
    }

    private IEnumerator PlayDelayedHurtAnimation()
    {
        isHurt = true; // Setze den Zustand auf verletzt

        // Warte für eine kurze Zeit 0.25 Sekunden
        yield return new WaitForSeconds(0.25f);

        // Spiele die Verletzungsanimation basierend auf der Blickrichtung ab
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

        isHurt = false; // Setze den Zustand auf nicht verletzt
    }

    public void PlayDeathAnimation()
    {
        isDead = true; // Der Spieler ist tot
        StopAllCoroutines(); // Stoppe alle laufenden Coroutinen

        // Spiele die Todesanimation basierend auf der Blickrichtung ab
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

        rb.velocity = Vector2.zero; // Setze die Geschwindigkeit auf Null, um jegliche Bewegung zu stoppen
    }
}