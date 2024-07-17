using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackAnimationFix : MonoBehaviour
{
    public Transform target;  // Das Zielobjekt, dem gefolgt werden soll
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public bool isFacingRight = false;
    public bool isAttacking = false;

    private Vector3 lastPosition;
    private float lastMovementX;

    private Coroutine currentAttackCoroutine;
    private int attackCounter = 0;

    void Start()
    {
        lastPosition = transform.position;
        lastMovementX = 0f;

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
    }

    void Update()
    {
        if (target != null)
        {
            Vector3 newPosition = new Vector3(target.position.x, transform.position.y, transform.position.z);
            transform.position = newPosition;

            float movementX = transform.position.x - lastPosition.x;

            if (Mathf.Abs(movementX) > 0.001f)
            {
                lastMovementX = movementX;

                if (movementX > 0 && !isFacingRight)
                {
                    Flip();
                }
                else if (movementX < 0 && isFacingRight)
                {
                    Flip();
                }
            }

            lastPosition = transform.position;
        }  
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (currentAttackCoroutine != null)
            {
                StopCoroutine(currentAttackCoroutine); // Stoppt die aktuelle Angriffsroutine, falls vorhanden
            }

            currentAttackCoroutine = StartCoroutine(DoAttack());
        }
    }

    IEnumerator DoAttack()
    {
        isAttacking = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        // Bestimme die Angriffsanimation basierend auf attackCounter
        string attackAnimation = (attackCounter % 2 == 0) ? "Attack1" : "Attack2";
        attackCounter++;

        // Spiele die entsprechende Angriffsanimation abhängig von der Blickrichtung
        if (isFacingRight)
        {
            // Überprüfe und spiele die richtige Animation für Hang und Xu ab
            if (animator.HasState(0, Animator.StringToHash($"Hang_{attackAnimation}_Right-Fix")))
            {
                animator.Play($"Hang_{attackAnimation}_Right-Fix", 0, 0f);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash($"Hang_{attackAnimation}_Left-Fix")))
            {
                animator.Play($"Hang_{attackAnimation}_Left-Fix", 0, 0f);
            }
        }

        yield return new WaitForSeconds(0.5f); // Wartezeit nach dem Angriff

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        isAttacking = false; // Beende den Angriffsmodus
        currentAttackCoroutine = null; // Setze die aktuelle Angriffsroutine auf null
    }
}