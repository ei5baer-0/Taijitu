using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 1.0f;
    public int regularAttackDamage = 1;
    public int ultAttackDamage = 3;
    public Transform attackPoint;
    public LayerMask enemyLayers;
    private PlayerInput playerInput;
    private UltManager ultManager;
    private PlayerMovement inputHandler;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        ultManager = GetComponent<UltManager>();
        inputHandler = GetComponent<PlayerMovement>();
        attackPoint = transform.Find("attackPoint");
        playerInput.actions["Attack"].performed += ctx => RegularAttack();
        playerInput.actions["Ult"].performed += ctx => UltAttack();
    }

    void Update()
    {
        // Aktualisiere die Position des attackPoint basierend auf isFacingRight
        if (inputHandler.isFacingRight)
        {
            attackPoint.localPosition = new Vector3(1.6f, attackPoint.localPosition.y, attackPoint.localPosition.z);
        }
        else
        {
            attackPoint.localPosition = new Vector3(-1.6f, attackPoint.localPosition.y, attackPoint.localPosition.z);
        }
    }

    void RegularAttack()
    {
        Attack(regularAttackDamage);
    }

    void UltAttack()
    {
        if (ultManager.currentUltIndex == 0)
        {
            Attack(ultAttackDamage);
            ultManager.currentUltIndex = ultManager.ultSprites.Length - 1;
            ultManager.UpdateUltImage();
        }
    }

    void Attack(int damage)
    {

        // Erkenne Treffer innerhalb des Angriffsbereichs
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.GetComponent<Enemy>().TakeDamage(damage);
            ultManager.IncreaseUlt();

        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}