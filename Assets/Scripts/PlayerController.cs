using UnityEngine;
using UnityEngine.InputSystem;

// MAIN CHARACTER: the runner. It stays in place; the track comes toward it.
// A/D (or arrows) change lane, Space jumps.
// It also owns the PROTECTED VALUES: Health and MoveSpeed (the run speed).
// It implements the IResettable interface, so the level can restart it.
public class PlayerController : MonoBehaviour, IResettable
{
    // Values set in the Inspector (private, but visible in Unity thanks to [SerializeField]).
    [SerializeField] private float startSpeed = 6f;
    [SerializeField] private float maxSpeed = 12f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private float laneChangeSpeed = 12f;
    [SerializeField] private float groundCheckDistance = 1.1f; // half the capsule height (1) + a small margin
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int startHealth = 100;
    [SerializeField] private float fallLimitY = -10f;

    // Private fields used while the game runs.
    private int health;
    private float moveSpeed;
    private int crystalsCollected;
    private int lane;              // -1 = left, 0 = middle, 1 = right
    private Rigidbody rb;
    private Vector3 startPosition;

    // PROTECTED VALUE with a guard in the setter:
    // health can never go below 0 and never above maxHealth.
    public int Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    // SECOND PROTECTED VALUE with a guard in the setter:
    // speed can never go below 1 and never above maxSpeed.
    public float MoveSpeed
    {
        get { return moveSpeed; }
        set
        {
            if (value < 1f)
            {
                moveSpeed = 1f;
            }
            else if (value > maxSpeed)
            {
                moveSpeed = maxSpeed;
            }
            else
            {
                moveSpeed = value;
            }
        }
    }

    // CALCULATED PROPERTY (get only): computed from health, not stored.
    public bool IsAlive
    {
        get { return health > 0; }
    }

    public int CrystalsCollected
    {
        get { return crystalsCollected; }
    }

    // Start values are set here (a MonoBehaviour has no constructor).
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints |= RigidbodyConstraints.FreezePositionZ; // the runner never moves forward or back
        startPosition = transform.position;
        ResetState();
        Debug.Log("Game started. Health: " + Health);
    }

    // From the IResettable interface: back to the start values and the start position.
    public void ResetState()
    {
        Health = startHealth;
        MoveSpeed = startSpeed;
        crystalsCollected = 0;
        lane = 0;
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero;
    }

    // Update: read the keyboard every frame.
    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        // One key press = one lane. Mathf.Clamp keeps the lane between -1 and 1.
        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            lane = Mathf.Clamp(lane - 1, -1, 1);
        }
        if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            lane = Mathf.Clamp(lane + 1, -1, 1);
        }

        if (keyboard.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // Falling off the map ends the game.
        if (transform.position.y < fallLimitY)
        {
            TakeDamage(Health);
        }
    }

    // FixedUpdate: slide the Rigidbody sideways to the chosen lane (physics runs here).
    private void FixedUpdate()
    {
        float targetX = startPosition.x + lane * laneWidth;
        Vector3 velocity = rb.linearVelocity;          // keep gravity / jump speed in y
        velocity.x = (targetX - rb.position.x) * laneChangeSpeed;
        rb.linearVelocity = velocity;
    }

    // Called by Obstacle: DECREASES health.
    public void TakeDamage(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health -= amount; // the setter guard keeps it >= 0
        Debug.Log("Hit! -" + amount + "  Health: " + Health);

        if (!IsAlive)
        {
            Debug.Log("GAME OVER");
        }
    }

    // Called by CrystalPickup: INCREASES health.
    public void Heal(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health += amount; // the setter guard keeps it <= maxHealth
        crystalsCollected++;
        Debug.Log("Healed +" + amount + "  Health: " + Health);
    }

    // Short ray down: are we standing on something?
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    // Very simple on-screen text, no UI setup needed.
    private void OnGUI()
    {
        GUI.skin.label.fontSize = 28; // big enough to read on a projector
        GUI.Label(new Rect(10, 10, 600, 40), "Health: " + Health + " / " + maxHealth);
        GUI.Label(new Rect(10, 50, 600, 40), "Crystals: " + crystalsCollected);
        GUI.Label(new Rect(10, 90, 600, 40), "Speed: " + MoveSpeed + " / " + maxSpeed);
        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 130, 600, 40), "GAME OVER - press R to restart");
        }
    }
}
