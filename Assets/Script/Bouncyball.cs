using UnityEngine;

public class Bouncyball : MonoBehaviour
{
    public float startSpeed = 15f;
    private Rigidbody2D rb;
    private Vector3 startPosition;
    private bool isRespawning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        startPosition = transform.position;
        LaunchBall();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Speed fix karo
        if (rb.linearVelocity.magnitude < 0.1f)
        {
            LaunchBall(); // Agar ball ruk jaye to dobara launch
            return;
        }

        if (Mathf.Abs(rb.linearVelocity.magnitude - startSpeed) > 0.1f)
            rb.linearVelocity = rb.linearVelocity.normalized * startSpeed;

        // Ball horizontal stuck na ho
        if (Mathf.Abs(rb.linearVelocity.y) < 1f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y > 0 ? 2f : -2f
            );
        }

        if (transform.position.y < -4f && !isRespawning)
        {
            isRespawning = true;
            rb.linearVelocity = Vector2.zero;
            transform.position = startPosition;

            if (GameManager.Instance != null)
                GameManager.Instance.LostLife();

            if (GameManager.Instance != null && GameManager.Instance.lives > 0)
                Invoke("LaunchBall", 1f);
        }
    }

    void LaunchBall()
    {
        isRespawning = false;
        // Thodi angle dete hain taake wall se sahi bounce ho
        rb.linearVelocity = new Vector2(0.3f, 1f).normalized * startSpeed;
    }
}