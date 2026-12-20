using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Manages the level: updates every Interactable each frame and restarts the level with R.
public class LevelManager : MonoBehaviour
{
    private PlayerController player;

    // A LIST OF THE BASE TYPE: it holds Obstacles, CrystalPickups and SpeedBoosts together.
    private List<Interactable> interactables = new List<Interactable>();

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        interactables.AddRange(FindObjectsByType<Interactable>(FindObjectsSortMode.None));
        Debug.Log("Level has " + interactables.Count + " interactable objects.");
    }

    private void Update()
    {
        // The track only moves while the player is alive; its speed is the player's run speed.
        float worldSpeed = 0f;
        if (player.IsAlive)
        {
            worldSpeed = player.MoveSpeed;
        }

        // POLYMORPHISM: the same call, but each object runs its own version of Tick.
        foreach (Interactable item in interactables)
        {
            item.Tick(Time.deltaTime, worldSpeed);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            RestartLevel();
        }
    }

    // Uses the INTERFACE: the player and every interactable are reset the same way.
    private void RestartLevel()
    {
        List<IResettable> resettables = new List<IResettable>();
        resettables.Add(player);
        resettables.AddRange(interactables);

        foreach (IResettable item in resettables)
        {
            item.ResetState();
        }
        Debug.Log("Level restarted.");
    }
}
