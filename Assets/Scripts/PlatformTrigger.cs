using UnityEngine;

public class PlatformTrigger : MonoBehaviour
{
    public MovingPlatform movingPlatform;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            movingPlatform.ActivatePlatform();
        }
    }
}