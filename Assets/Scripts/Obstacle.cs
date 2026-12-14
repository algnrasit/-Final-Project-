using UnityEngine;

// DECREASES the protected value: touching an obstacle costs health.
public class Obstacle : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    // Obstacles have a normal (solid) collider, so we use OnCollisionEnter.
    private void OnCollisionEnter(Collision collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
