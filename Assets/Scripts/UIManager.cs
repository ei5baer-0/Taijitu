using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject player1; // Referenz auf Spieler 1
    public GameObject player2; // Referenz auf Spieler 2
    public GameObject player1Object; // Objekt für Spieler 1
    public GameObject player2Object; // Objekt für Spieler 2 
    public float playerMovementUnit = 10.0f; // Einheiten, die die Spieler sich bewegen müssen, bevor das Objekt bewegt wird
    public float objectMovementUnit = 4.0f; // Einheiten, um die das Objekt bewegt wird

    private Vector3 player1StartPos; // Startposition von Spieler 1
    private Vector3 player2StartPos; // Startposition von Spieler 2

    void Start()
    {
        // Startpositionen der Spieler speichern
        player1StartPos = player1.transform.position;
        player2StartPos = player2.transform.position;
    }

    void Update()
    {
        CheckPlayerMovement();
    }

    // Überprüft, ob Spieler sich genug bewegt haben, um das Objekt zu bewegen
    void CheckPlayerMovement()
    {
        float player1Distance = Vector3.Distance(player1StartPos, player1.transform.position);
        float player2Distance = Vector3.Distance(player2StartPos, player2.transform.position);

        // Wenn Spieler 1 genug bewegt hat, bewege das Objekt
        if (player1Distance >= playerMovementUnit)
        {
            MoveObject(player1, player1Object, ref player1StartPos);
        }

        // Wenn Spieler 2 genug bewegt hat, bewege das Objekt
        if (player2Distance >= playerMovementUnit)
        {
            MoveObject(player2, player2Object, ref player2StartPos);
        }
    }

    // Bewegt das Objekt entsprechend der Bewegung des Spielers
    void MoveObject(GameObject player, GameObject movingObject, ref Vector3 startPos)
    {
        // Bestimmt die Richtung, in die das Objekt bewegt werden soll (rechts oder links vom Spieler)
        Vector3 direction = (player.transform.position.x > startPos.x) ? Vector3.right : Vector3.left;
        // Bewegt das Objekt um die definierte Einheit
        movingObject.transform.position += direction * objectMovementUnit;
        startPos = player.transform.position; // Startposition aktualisieren
    }
}
