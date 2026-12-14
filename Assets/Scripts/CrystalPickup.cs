using UnityEngine;

// INCREASES the protected value: collecting a crystal heals the player.
public class CrystalPickup : MonoBehaviour
{
    [SerializeField] private string crystalName = "Blue Crystal";
    [SerializeField] private int healAmount = 25;
    [SerializeField] private float spinSpeed = 90f;

    // An object of the DATA CLASS.
    private CrystalData data;

    private void Start()
    {
        // Here the game creates an object with "new".
        data = new CrystalData(crystalName, healAmount);
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    // Pickups have "Is Trigger" on, so we use OnTriggerEnter.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && player.IsAlive)
        {
            player.Heal(data.HealAmount);
            Debug.Log("Collected " + data.CrystalName);
            Destroy(gameObject);
        }
    }
}
