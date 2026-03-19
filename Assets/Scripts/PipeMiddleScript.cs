using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float deadZone = -15f;
    private LogicScript logic;
    private bool scored = false;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
    }

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (transform.position.x < deadZone)
            Destroy(gameObject);
    }
}