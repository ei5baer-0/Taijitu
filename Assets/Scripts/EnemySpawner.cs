using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab1; //DarkEnemy
    public GameObject enemyPrefab2; //LightEnemy
    public GameObject player1; //DarkPlayer
    public GameObject player2; //LightPlayer
    public float spawnInterval = 3.0f; //Spawnzeiten in Sekunden
    public float minSpawnDistance = 5.0f; // Minimale Entfernung von den Spielern
    public float maxSpawnDistance = 10.0f; // Maximale Entfernung von den Spielern
    public float maxEnemy = 6.0f; //Maximale Gegner auf dem Spielfeld
    private float currentEnemy; //Wie viele Gegner gerade auf dem Feld sind
    public float verticalOffset = 0.0f; // Höhe, auf der die Gegner spawnen sollen
    private float timer;

    void Start()
    {
        timer = spawnInterval;
        currentEnemy = 0;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0 && currentEnemy <= maxEnemy - 1)
        {
            SpawnEnemy();
            timer = spawnInterval;
            currentEnemy++;
        }
    }

    void SpawnEnemy()
    {
        int enemyType = Random.Range(0, 2);
        GameObject enemyPrefab = (enemyType == 0) ? enemyPrefab1 : enemyPrefab2;
        GameObject targetPlayer = (enemyType == 0) ? player1 : player2;

        Vector3 playerPosition = targetPlayer.transform.position;
        Vector3 spawnOffset = new Vector3(Random.Range(-1f, 1f), 0, 0).normalized * Random.Range(minSpawnDistance, maxSpawnDistance);

        Vector3 spawnPosition = playerPosition + spawnOffset;
        spawnPosition.y = playerPosition.y + verticalOffset; // Setze die Höhe der Spawn-Position mit Offset
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.GetComponent<Enemy>().targetPlayer = targetPlayer;
    }
}