using UnityEngine;

public class Bird : MonoBehaviour, IPlayerController
{
    public float jumpForce = 5f;  // тут установила скорость взлета
    public float maxHoldTime = 0.25f;  //тут регулировка взлета(максимальная)

    private Rigidbody2D rb;
    private bool isDead;
    private bool isJumping;
    private float holdTimer;

    void Start()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
    }

      public void StartJump()
    {
        if (isDead) return;

        rb.linearVelocity = new Vector2(0f, jumpForce);
        isJumping = true;
        holdTimer = 0f;
        GameEvents.RaisePlayerJumped();
    }

    public void HoldJump()
    {
        if (isDead || !isJumping) return;

        holdTimer += Time.deltaTime;

        if (holdTimer < maxHoldTime)
            rb.linearVelocity = new Vector2(0f, jumpForce);//нужно чтобы продолжали лететь вверх
        else
            isJumping = false;
    }

    public void EndJump()
    {
        isJumping = false;//метод срабатывает когда отпускаю кнопку прыжка и он постепенно снижается
    }

      void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
               if (other.GetComponent<ScoreZone>() != null) return;//чтобы пространство между колоннами не убивала птичку

        Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        GameEvents.RaisePlayerDied();
    }
}