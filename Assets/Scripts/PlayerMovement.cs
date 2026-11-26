
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Bouncing")]
    public float normalBounceForce = 10f;
    public float highBounceForce = 12f;
    public float lowBounceForce = 8f;

    [Header("Ground Detection")]
    public LayerMask groundLayer;

    [Header("Maximum Height")]
    public Camera mainCamera;
    public float cameraTopPadding = 0.5f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    private bool moveLeft;
    private bool moveRight;

    // Prevent multiple bounces from the same landing
    private float lastBounceTime;
    private float bounceCooldown = 0.1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void FixedUpdate()
    {
        // Horizontal movement
        float horizontalInput = 0f;

        if (moveLeft)
        {
            horizontalInput = -1f;
        }
        else if (moveRight)
        {
            horizontalInput = 1f;
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        LimitBounceHeight();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckForBounce(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckForBounce(collision);
    }

    void CheckForBounce(Collision2D collision)
    {
        // Only bounce from objects on the Ground layer
        if ((groundLayer.value & (1 << collision.gameObject.layer)) == 0)
        {
            return;
        }

        // Don't bounce while travelling upwards
        if (rb.linearVelocity.y > 0.1f)
        {
            return;
        }

        // Avoid repeated bounces in the same moment
        if (Time.time - lastBounceTime < bounceCooldown)
        {
            return;
        }

        // Check whether the player landed on top of a surface
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);

            if (contact.normal.y > 0.5f)
            {
                Bounce();
                return;
            }
        }
    }

    void Bounce()
    {
        float bounceForce;

        int randomBounce = Random.Range(0, 10);

        if (randomBounce < 7)
        {
            // 70% normal bounce
            bounceForce = normalBounceForce;
        }
        else if (randomBounce < 9)
        {
            // 20% high bounce
            bounceForce = highBounceForce;
        }
        else
        {
            // 10% low bounce
            bounceForce = lowBounceForce;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);

        lastBounceTime = Time.time;
        
      //  Debug.Log("Bounced with force: " + bounceForce);
    }

    void LimitBounceHeight()
    {
        if (mainCamera == null || !mainCamera.orthographic)
        {
            return;
        }

        // Calculate the top of the camera
        float cameraTop = mainCamera.transform.position.y + mainCamera.orthographicSize;

        // Keep the whole player visible
        float playerHalfHeight = playerCollider.bounds.extents.y;

        float maxPlayerHeight = cameraTop - playerHalfHeight - cameraTopPadding;

        // Stop the player moving above the limit
        if (playerCollider.bounds.max.y > cameraTop - cameraTopPadding)
        {
            float correction = maxPlayerHeight - playerCollider.bounds.center.y;

            rb.position = new Vector2(rb.position.x, rb.position.y + correction);

            if (rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            }
        }
    }

    public void SetMoveLeft(bool pressed)
    {
        moveLeft = pressed;
    }

    public void SetMoveRight(bool pressed)
    {
        moveRight = pressed;
    }
}
