using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public float speed = 2.0f; // Bewegungsgeschwindigkeit des Gegners
    public float stopDistance = 0.5f; // Abstand, den der Gegner zum Spieler halten soll
    public float attackDistance = 0.5f; // Abstand, bei dem der Gegner angreift
    public float attackInterval = 2.0f; // Angriffsintervall in Sekunden
    public int health = 3; // Leben eines Gegners
    private float attackTimer; // Timer, wann der Gegner wieder angreifen kann

    public UnityEvent onDeath; // Unity-Event, das ausgelöst wird, wenn der Gegner stirbt.

    public Animator animator;
    public GameObject targetPlayer; // Objekt für den Zielspieler
    public LifeManager lifeManager;

    // Private Variablen, um den Zustand des Gegners zu verfolgen.
    private bool isHurt = false;
    private bool isDead = false;
    private bool isAttacking = false;

    void Start()
    {
        // Wenn ein Zielspieler festgelegt ist, wird der LifeManager des Zielspielers zugewiesen.
        if (targetPlayer != null)
        {
            lifeManager = targetPlayer.GetComponent<LifeManager>();
        }
        // Setzt den Angriffstimer auf das Angriffsintervall.
        attackTimer = attackInterval;
    }

    void Update()
    {
        // Wenn der Gegner tot ist, wird die Methode abgebrochen.
        if (isDead) return;

        // Wenn ein Zielspieler vorhanden ist und der Gegner nicht verletzt ist.
        if (targetPlayer != null && !isHurt)
        {
            // Berechnet die Distanz zum Zielspieler.
            float distance = Vector3.Distance(transform.position, targetPlayer.transform.position);

            // Wenn die Distanz größer als der Stoppabstand ist, bewegt sich der Gegner in Richtung des Zielspielers.
            if (distance > stopDistance)
            {
                Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
                transform.position += new Vector3(direction.x, 0, 0) * speed * Time.deltaTime;

                PlayWalkAnimation(direction);
            }
            // Wenn die Distanz kleiner oder gleich dem Angriffsabstand ist, bereitet sich der Gegner auf einen Angriff vor.
            else if (distance <= attackDistance)
            {
                if (!isAttacking)
                {
                    PlayIdleAnimation();
                }

                attackTimer -= Time.deltaTime;

                if (attackTimer <= 0)
                {
                    Attack();
                    attackTimer = attackInterval;
                }
            }
        }
    }

    // Spielt die Idle-Animation abhängig von der Richtung.
    void PlayIdleAnimation()
    {
        Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;

        if (direction.x > 0)
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Idle_Right")))
            {
                animator.Play("DSlime_Idle_Right");
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Idle_Right")))
            {
                animator.Play("LSlime_Idle_Right");
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Idle_Left")))
            {
                animator.Play("DSlime_Idle_Left");
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Idle_Left")))
            {
                animator.Play("LSlime_Idle_Left");
            }
        }
    }

    // Spielt die Walk-Animation abhängig von der Richtung.
    void PlayWalkAnimation(Vector3 direction)
    {
        if (direction.x > 0)
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Walk_Right")))
            {
                animator.Play("DSlime_Walk_Right");
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Walk_Right")))
            {
                animator.Play("LSlime_Walk_Right");
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Walk_Left")))
            {
                animator.Play("DSlime_Walk_Left");
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Walk_Left")))
            {
                animator.Play("LSlime_Walk_Left");
            }
        }
    }

    // Spielt die Attack-Animation abhängig von der Richtung.
    void PlayAttackAnimation(Vector3 direction)
    {
        if (direction.x > 0)
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Attack_Right")))
            {
                animator.Play("DSlime_Attack_Right");
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Attack_Right")))
            {
                animator.Play("LSlime_Attack_Right");
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Attack_Left")))
            {
                animator.Play("DSlime_Attack_Left");
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Attack_Left")))
            {
                animator.Play("LSlime_Attack_Left");
            }
        }
    }

    // Führt den Angriff durch, indem dem LifeManager des Zielspielers Schaden zugefügt wird.
    void Attack()
    {
        if (lifeManager != null)
        {
            Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
            PlayAttackAnimation(direction);
            isAttacking = true;
            Invoke("FinishAttack", 0.5f);
            lifeManager.TakeDamage();
        }
    }

    // Beendet den Angriff.
    void FinishAttack()
    {
        isAttacking = false;
    }

    // Methode, um dem Gegner Schaden zuzufügen.
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        // Wenn die Gesundheit auf 0 fällt, stirbt der Gegner.
        if (health <= 0)
        {
            Die();
        }
        // Ansonsten spielt der Gegner die Hurt-Animation ab.
        else
        {
            Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
            StartCoroutine(HurtCoroutine(direction));
        }
    }

    // Spielt die Hurt-Animation abhängig von der Richtung.
    void PlayHurtAnimation(Vector3 direction)
    {
        if (direction.x > 0)
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Hurt_Right")))
            {
                animator.Play("DSlime_Hurt_Right", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Hurt_Right")))
            {
                animator.Play("LSlime_Hurt_Right", 0);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Hurt_Left")))
            {
                animator.Play("DSlime_Hurt_Left", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Hurt_Left")))
            {
                animator.Play("LSlime_Hurt_Left", 0);
            }
        }
    }

    // Coroutine, um die Hurt-Animation abzuspielen und den Gegner für eine kurze Zeit in einen verletzten Zustand zu versetzen.
    private IEnumerator HurtCoroutine(Vector3 direction)
    {
        isHurt = true;
        PlayHurtAnimation(direction);
        yield return new WaitForSeconds(0.5f);
        isHurt = false;
    }

    // Spielt die Death-Animation abhängig von der Richtung.
    void PlayDeathAnimation(Vector3 direction)
    {
        if (direction.x > 0)
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Death_Right")))
            {
                animator.Play("DSlime_Death_Right", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Death_Right")))
            {
                animator.Play("LSlime_Death_Right", 0);
            }
        }
        else
        {
            if (animator.HasState(0, Animator.StringToHash("DSlime_Death_Left")))
            {
                animator.Play("DSlime_Death_Left", 0);
            }
            if (animator.HasState(0, Animator.StringToHash("LSlime_Death_Left")))
            {
                animator.Play("LSlime_Death_Left", 0);
            }
        }
    }

    // Methode, die ausgeführt wird, wenn der Gegner stirbt.
    void Die()
    {
        if (!isDead)
        {
            isDead = true;
            Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
            PlayDeathAnimation(direction);
            StartCoroutine(DeathCoroutine());
        }
    }

    // Coroutine, die nach einer Verzögerung das Spielobjekt zerstört.
    private IEnumerator DeathCoroutine()
    {
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        onDeath.Invoke();
        Destroy(gameObject);
    }
}