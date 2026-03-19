using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength = 10f;
    public LogicScript logic;
    public bool birdIsAlive = true;

    void Start()
    {
        logic = FindFirstObjectByType<LogicScript>();
    }
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) ||
             Input.GetKeyDown(KeyCode.UpArrow) ||
             Input.GetMouseButtonDown(0)) && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }

        if (myRigidbody.linearVelocity.y > 0)
            transform.rotation = Quaternion.Euler(0, 0, 25f);
        else
            transform.rotation = Quaternion.Euler(0, 0,
                Mathf.Clamp(myRigidbody.linearVelocity.y * -3f, -90f, 0f));
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        birdIsAlive = false;
    }
}
