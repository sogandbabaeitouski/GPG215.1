
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveDistance = 5f;
    [SerializeField] float moveSpeed = 20f;
    [SerializeField] float returnDelay = 3f;

    private Rigidbody2D rb;

    private Vector2 startPosition;
    private Vector2 targetPosition;

    private bool isMoving;
    private bool isWaiting;
    private bool isReturning;

    // The platform can only activate once per level attempt
    private bool hasActivated;

    private float waitTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        startPosition = rb.position;
        targetPosition = startPosition + Vector2.right * moveDistance;
    }

    void FixedUpdate()
    {
        if (isMoving)
        {
            Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, moveSpeed * Time.fixedDeltaTime);

            rb.MovePosition(newPosition);

            if (newPosition == targetPosition)
            {
                isMoving = false;
                isWaiting = true;
                waitTimer = returnDelay;
            }
        }
        else if (isWaiting)
        {
            waitTimer -= Time.fixedDeltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                isReturning = true;
            }
        }
        else if (isReturning)
        {
            Vector2 newPosition = Vector2.MoveTowards(rb.position, startPosition, moveSpeed * Time.fixedDeltaTime);

            rb.MovePosition(newPosition);

            if (newPosition == startPosition)
            {
                isReturning = false;
            }
        }
    }

    public void ActivatePlatform()
    {
        // Do nothing if the platform has already activated
        if (hasActivated)
        {
            return;
        }

        hasActivated = true;
        isMoving = true;
    }
}
