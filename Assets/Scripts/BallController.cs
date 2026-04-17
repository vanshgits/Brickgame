using UnityEngine;
using UnityEngine.InputSystem;

public class BallController : MonoBehaviour
{
    public float startSpeed = 6f;
    private Rigidbody2D rb;
    private bool started = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!started && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            started = true;
            rb.linearVelocity = new Vector2(UnityEngine.Random.Range(-1f, 1f), 1f).normalized * startSpeed;
        }
    }
}