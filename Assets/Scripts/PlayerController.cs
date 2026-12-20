using UnityEngine;
using UnityEngine.InputSystem;

// MAIN CHARACTER: the cube the player moves with the keyboard.
// It also owns the PROTECTED VALUES: Health and MoveSpeed.
// It implements the IResettable interface, so the level can restart it.
public class PlayerController : MonoBehaviour, IResettable
{
    // Values set in the Inspector (private, but visible in Unity thanks to [SerializeField]).
    [SerializeField] private float startSpeed = 6f;
    [SerializeField] private float maxSpeed = 12f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int startHealth = 100;
    [SerializeField] private float fallLimitY = -10f;

    // Private fields used while the game runs.
    private int health;
    private float moveSpeed;
    private int crystalsCollected;
    private Rigidbody rb;
    private Vector3 moveInput;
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
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero;
    }

    // Update: read the keyboard every frame.
    private void Update()
    {
        if (!IsAlive)
        {
            moveInput = Vector3.zero;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float x = 0f;
        float z = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z += 1f;
        moveInput = new Vector3(x, 0f, z).normalized;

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

    // FixedUpdate: move the Rigidbody (physics runs here).
    private void FixedUpdate()
    {
        Vector3 velocity = moveInput * MoveSpeed;
        velocity.y = rb.linearVelocity.y; // keep gravity / jump speed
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
        return Physics.Raycast(transform.position, Vector3.down, 0.6f);
    }

    // Very simple on-screen text, no UI setup needed.
    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 25), "Health: " + Health + " / " + maxHealth);
        GUI.Label(new Rect(10, 35, 300, 25), "Crystals: " + crystalsCollected);
        GUI.Label(new Rect(10, 60, 300, 25), "Speed: " + MoveSpeed + " / " + maxSpeed);
        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 85, 300, 25), "GAME OVER - press R to restart");
        }
    }
}
