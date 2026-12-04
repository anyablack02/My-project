using UnityEngine;

public class Bird : MonoBehaviour
{
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private bool isDead;

    void Start()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(0f, jumpForce);
            GameEvents.RaisePlayerJumped();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        GameEvents.RaisePlayerDied();
    }
}