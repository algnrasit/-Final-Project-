using UnityEngine;

// CHILD CLASS 2: a crystal INCREASES the player's health and then disappears.
// The touch code (OnTriggerEnter, GetComponent, Destroy) is in the base class Interactable.
public class CrystalPickup : Interactable
{
    [SerializeField] private string crystalName = "Blue Crystal";
    [SerializeField] private float spinSpeed = 90f;

    // An object of the DATA CLASS.
    private CrystalData data;

    private void Start()
    {
        data = new CrystalData(crystalName, amount); // created with "new"
        destroyAfterUse = true;                      // protected field from the base class
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    protected override void Apply(PlayerController player)
    {
        base.Apply(player);            // keep the parent's behaviour (log message)
        player.Heal(data.HealAmount);  // then add our own behaviour
    }
}
