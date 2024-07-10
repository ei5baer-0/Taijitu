using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2.0f;
    public GameObject targetPlayer;
    private LifeManager lifeManager;

    void Start()
    {
        if (targetPlayer != null)
        {
            lifeManager = targetPlayer.GetComponent<LifeManager>();
        }
    }

    void Update()
    {
        if (targetPlayer != null)
        {
            Vector3 direction = (targetPlayer.transform.position - transform.position).normalized;
            transform.position += new Vector3(direction.x, 0, 0) * speed * Time.deltaTime;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == targetPlayer)
        {
            lifeManager.TakeDamage();
            // Optional: Zerstöre den Gegner nach dem Treffer
            Destroy(gameObject);
        }
    }
}
