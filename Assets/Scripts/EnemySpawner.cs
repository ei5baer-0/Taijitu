using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab1; // Prefab für Gegner Typ 1
    public GameObject enemyPrefab2; // Prefab für Gegner Typ 2
    public GameObject player1; // Referenz auf Spieler 1
    public GameObject player2; // Referenz auf Spieler 2
    public float spawnInterval = 3.0f; // Intervall in Sekunden, in dem neue Gegner erscheinen
    public float minSpawnDistance = 5.0f; // Minimale Entfernung von den Spielern, in der Gegner spawnen können
    public float maxSpawnDistance = 10.0f; // Maximale Entfernung von den Spielern, in der Gegner spawnen können
    public float spawnHeightOffset1 = 1.0f; // Höhenoffset für Gegner Typ 1
    public float spawnHeightOffset2 = 1.0f; // Höhenoffset für Gegner Typ 2
    public int maxEnemies = 4; // Maximal erlaubte Anzahl aktiver Gegner

    // Liste zur Verfolgung der aktuell aktiven Gegner
    private List<GameObject> activeEnemies = new List<GameObject>();
    private float timer;

    void Start()
    {
        timer = spawnInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime; // Verringert den Timer um die vergangene Zeit seit dem letzten Frame

        // Überprüft, ob der Timer abgelaufen ist und die Anzahl aktiver Gegner unter dem Maximum liegt und Spawnt wenn nicht ein Gegner
        if (timer <= 0 && activeEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
            timer = spawnInterval;
        }
    }

    // Methode zum Spawnen eines neuen Gegners
    void SpawnEnemy()
    {
        // Zufällig den Gegnertyp auswählen
        int enemyType = Random.Range(0, 2);
        GameObject enemyPrefab = (enemyType == 0) ? enemyPrefab1 : enemyPrefab2;
        GameObject targetPlayer = (enemyType == 0) ? player1 : player2;

        // Position des Zielspielers abrufen
        Vector3 playerPosition = targetPlayer.transform.position;
        float spawnY;

        // Wähle den entsprechenden Höhenoffset basierend auf dem Gegnertyp
        if (enemyType == 0)
        {
            spawnY = playerPosition.y + spawnHeightOffset1;
        }
        else
        {
            spawnY = playerPosition.y + spawnHeightOffset2;
        }

        // Berechnet eine zufällige Position in der Nähe des Zielspielers innerhalb des festgelegten Bereichs
        Vector3 spawnOffset = new Vector3(Random.Range(-1f, 1f), 0, 0).normalized * Random.Range(minSpawnDistance, maxSpawnDistance);
        Vector3 spawnPosition = new Vector3(playerPosition.x + spawnOffset.x, spawnY, playerPosition.z + spawnOffset.z);

        // Instanziiert einen neuen Gegner am berechneten Spawnpunkt
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity); 
        enemy.GetComponent<Enemy>().targetPlayer = targetPlayer; // Setzt den Zielspieler des Gegners
        // Fügt einen Listener hinzu, der auf den Tod des Gegners reagiert
        enemy.GetComponent<Enemy>().onDeath.AddListener(() => OnEnemyDeath(enemy));
        // Fügt den neuen Gegner zur Liste der aktiven Gegner hinzu
        activeEnemies.Add(enemy);
    }

    // Methode, die aufgerufen wird, wenn ein Gegner stirbt
    void OnEnemyDeath(GameObject enemy)
    {
        activeEnemies.Remove(enemy);
        Destroy(enemy);

        // Spawnen eines neuen Gegners, wenn die aktive Anzahl unter dem Maximum liegt
        if (activeEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
        }
    }
}