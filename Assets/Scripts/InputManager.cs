using UnityEngine;

public class InputManager : MonoBehaviour
{
    public LifeManager player1LifeManager;
    public LifeManager player2LifeManager;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            player1LifeManager.TakeDamage();
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            player2LifeManager.TakeDamage();
        }
    }
}