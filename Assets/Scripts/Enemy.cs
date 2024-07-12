using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2.0f;
    public GameObject targetPlayer;
    private LifeManager lifeManager;
    public float stopDistance = 0.5f; // Abstand, den der Gegner zum Spieler halten soll
    public float attackDistance = 0.5f; // Abstand, bei dem der Gegner angreift
    public float attackInterval = 2.0f; // Angriffsintervall in Sekunden

    private float attackTimer;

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
            }
            else if (distance <= attackDistance)
            {
                attackTimer -= Time.deltaTime;
                if (attackTimer <= 0)
                {
                    Attack();
                    attackTimer = attackInterval; // Resettet den Timer nach dem Angriff
                }
            }
        }
    }

    void Attack()
    {
        if (lifeManager != null)
        {
            lifeManager.TakeDamage();
        }
    }
}
