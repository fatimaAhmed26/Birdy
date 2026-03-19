using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    private LogicScript logic;
    private bool scored = false;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!scored && other.gameObject.name == "Bird")
        {
            scored = true;
            logic.AddScore(1);
        }
    }
}