using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject player1;
    public GameObject player2;
    public GameObject player1Object; // Spieler 1 Object
    public GameObject player2Object; // Spieler 2 Object
    public float playerMovementUnit = 10.0f; // Einheiten, die die Spieler sich bewegen müssen
    public float objectMovementUnit = 4.0f; // Einheiten, die den Curser bewegen

    private Vector3 player1StartPos;
    private Vector3 player2StartPos;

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

    void CheckPlayerMovement()
    {
        float player1Distance = Vector3.Distance(player1StartPos, player1.transform.position);
        float player2Distance = Vector3.Distance(player2StartPos, player2.transform.position);

        if (player1Distance >= playerMovementUnit)
        {
            MoveObject(player1, player1Object, ref player1StartPos);
        }

        if (player2Distance >= playerMovementUnit)
        {
            MoveObject(player2, player2Object, ref player2StartPos);
        }
    }

    void MoveObject(GameObject player, GameObject movingObject, ref Vector3 startPos)
    {
        Vector3 direction = (player.transform.position.x > startPos.x) ? Vector3.right : Vector3.left;
        movingObject.transform.position += direction * objectMovementUnit;
        startPos = player.transform.position; // Startposition aktualisieren
    }
}
