using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public float speed = 2.0f;
    public float stopDistance = 0.5f; // Abstand, den der Gegner zum Spieler halten soll
    public float attackDistance = 0.5f; // Abstand, bei dem der Gegner angreift
    public float attackInterval = 2.0f; // Angriffsintervall in Sekunden
    public int health = 3;
    private float attackTimer;

    public UnityEvent onDeath;

    public Animator animator;
    public GameObject targetPlayer;
    private LifeManager lifeManager;

    private bool isAttacking = false;

    void Start()
    {
        if (targetPlayer != null)
        {
            lifeManager = targetPlayer.GetComponent<LifeManager>();
        }
        attackTimer = attackInterval; // Setzt den Timer auf das Angriffsintervall
    }

    void Update()
    {
        if (targetPlayer != null)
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
                    attackTimer = attackInterval; // Resettet den Timer nach dem Angriff
                }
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
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        onDeath.Invoke();
        Destroy(gameObject);
    }
}