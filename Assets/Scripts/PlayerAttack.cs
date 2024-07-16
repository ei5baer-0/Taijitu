using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 1.0f; // Reichweite des Angriffs
    public int regularAttackDamage = 1; // Schaden des normalen Angriffs
    public int ultAttackDamage = 3; // Schaden des Ultimativ-Angriffs
    public Transform attackPoint; // Position des Angriffspunkts
    public LayerMask enemyLayers; // Layer für Feinde

    private PlayerInput playerInput;
    private UltManager ultManager;
    private PlayerMovement inputHandler;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        ultManager = GetComponent<UltManager>();
        inputHandler = GetComponent<PlayerMovement>();
        attackPoint = transform.Find("attackPoint");

        // Event-Listener für die Angriffsaktionen registrieren
        playerInput.actions["Attack"].started += ctx => RegularAttack();
        playerInput.actions["Ult"].started += ctx => UltAttack();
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
        Attack(regularAttackDamage); // Führt einen normalen Angriff aus
    }

    void UltAttack()
    {
        if (ultManager.currentUltIndex == 0)
        {
            Attack(ultAttackDamage); // Führt einen Ultimativ-Angriff aus, wenn verfügbar
            ultManager.currentUltIndex = ultManager.ultSprites.Length - 1; // Setzt den Index des Ultimativ-Angriffs zurück
            ultManager.UpdateUltImage(); // Aktualisiert das UI für den Ultimativ-Angriff
        }
    }

    void Attack(int damage)
    {

        // Erkenne Treffer innerhalb des Angriffsbereichs
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.GetComponent<Enemy>().TakeDamage(damage); // Fügt dem Feind Schaden zu
            ultManager.IncreaseUlt(); // Erhöht den Ultimativ-Angriff-Zähler

        }
    }

    void OnDrawGizmosSelected()
    {
        // Zeichnet den Angriffsbereich als Drahtkugel im Editor
        if (attackPoint == null)
            return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}