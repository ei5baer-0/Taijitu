using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public float speed = 2.0f; // Bewegungsgeschwindigkeit des Enemy
    public float stopDistance = 0.5f; // Abstand, den der Enemy zum Spieler halten soll
    public float attackDistance = 0.5f; // Abstand, bei dem der Enemy angreift
    public float attackInterval = 2.0f; // Angriffsintervall in Sekunden
    public int health = 3; // Leben eines Enemy
    private float attackTimer;

    public UnityEvent onDeath;

    public Animator animator;
    public GameObject targetPlayer;
    public LifeManager lifeManager;
    private bool isHurt = false;
    private bool isDead = false;

    private bool isAttacking = false;

    void Start()
    {
        if (targetPlayer != null)
        {
            lifeManager = targetPlayer.GetComponent<LifeManager>();
        }
        attackTimer = attackInterval; // setzt Timer auf Angriffsintervall
    }

    void Update()
    {
        if (isDead) return;

        if (targetPlayer != null && !isHurt)
        {
            float distance = Vector3.Distance(transform.position, targetPlayer.transform.position);
            if (distance > stopDistance)
            {
                Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
                transform.position += new Vector3(direction.x, 0, 0) * speed * Time.deltaTime;

                PlayWalkAnimation(direction);
            }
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
                    attackTimer = attackInterval; // Zurücksetzen des Timer nach Angriff
                }
            }
        }
    }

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

    void FinishAttack()
    {
        isAttacking = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
            StartCoroutine(HurtCoroutine(direction));
        }
    }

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

    private IEnumerator HurtCoroutine(Vector3 direction)
    {
        isHurt = true;
        PlayHurtAnimation(direction);
        yield return new WaitForSeconds(0.5f);
        isHurt = false;
    }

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

    private IEnumerator DeathCoroutine()
    {
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        onDeath.Invoke();
        Destroy(gameObject);
    }
}