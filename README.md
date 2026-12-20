# Crystal Parkour

A small 3D endless-runner game made in Unity 6. The runner stays in place and the track comes toward it: change between 3 lanes and jump over low obstacles. Every obstacle you hit costs health, spinning crystals heal you, and floating speed pads make the track faster. Objects that pass the runner come back from the far end, so the run never ends. If your health reaches 0 the game is over; press **R** to restart.

## Controls
- **A / D** or **left / right arrow**: change lane
- **Space**: jump
- **R**: restart the level

## Classes (all in `Assets/Scripts/`)

| File | Class | Role |
|---|---|---|
| `PlayerController.cs` | `PlayerController` | Main character: lanes, jump, Health and MoveSpeed (run speed) |
| `Interactable.cs` | `Interactable` | Abstract base class for everything the player can touch |
| `Obstacle.cs` | `Obstacle` | Child 1: takes health |
| `CrystalPickup.cs` | `CrystalPickup` | Child 2: gives health, spins |
| `SpeedBoost.cs` | `SpeedBoost` | Child 3: gives speed, floats up and down |
| `CrystalData.cs` | `CrystalData` | Normal C# data class (name, heal amount) |
| `LevelManager.cs` | `LevelManager` | Moves all interactables toward the player through a list, restarts the level |
| `IResettable.cs` | `IResettable` | Interface: "this object can be reset" |

## OOP MAP

| # | Checklist item | Where (file → class / member) | Concept from class |
|---|---|---|---|
| 1 | All fields private / protected / `[SerializeField] private` | Every file. Examples: `PlayerController` → `[SerializeField] private float startSpeed`, `private int health`; `Interactable` → `[SerializeField] protected int amount` | **Encapsulation**, access modifiers, `[SerializeField]` |
| 1 | Property with a guard in the setter (1) | `PlayerController.cs` → `Health` (never below 0, never above `maxHealth`; `private set`) | **Property**, get/set, **guard** |
| 1 | Property with a guard in the setter (2) | `PlayerController.cs` → `MoveSpeed`, the run speed (never below 1, never above `maxSpeed`) | **Property**, **guard** |
| 1 | (extra) Calculated property | `PlayerController.cs` → `IsAlive` (get only, `health > 0`) | **Calculated property** |
| 2 | Normal C# class with a constructor with parameters, used in the game | `CrystalData.cs` → `CrystalData(string crystalName, int healAmount)`; created with `new` in `CrystalPickup.Start()` | **Class / object**, **constructor**, `new`, `this` |
| 3 | 1 base class and at least 3 child classes | Base: `Interactable.cs` → `Interactable`. Children: `Obstacle`, `CrystalPickup`, `SpeedBoost` (`: Interactable`) | **Inheritance** |
| 3 | Shared code only in the base class | `Interactable.cs` → `OnTriggerEnter`, `OnCollisionEnter`, `Touch()` (GetComponent, hide after use) | **Inheritance**, code reuse |
| 4 | virtual / override method called through a list of the base type | `Interactable.cs` → `public virtual void Tick(float deltaTime, float worldSpeed)` (base: move toward the player and recycle); overridden in `CrystalPickup` (also spin) and `SpeedBoost` (also float); `Obstacle` keeps the base version. Called in `LevelManager.cs` → `Update()` with `foreach (Interactable item in interactables) item.Tick(...)` on a `List<Interactable>` | **virtual / override**, **polymorphism** |
| 4 | (extra) `base.` call | `CrystalPickup.Tick` and `SpeedBoost.Tick` call `base.Tick(...)`; `SpeedBoost.ResetState()` calls `base.ResetState()` | **base** keyword |
| 5 | Abstract base class with an abstract method | `Interactable.cs` → `public abstract class Interactable` with `protected abstract void Apply(PlayerController player)`; each child overrides `Apply` | **Abstract class**, **abstract method** |
| 5 | Interface used in at least 2 classes | `IResettable.cs` → `IResettable { void ResetState(); }`, implemented by `PlayerController` and `Interactable` (so all 3 children too). Used in `LevelManager.RestartLevel()` through a `List<IResettable>` | **Interface** |
| 6 | At least 6 own classes, no class that does everything | 7 classes + 1 interface (table above). Movement/health in `PlayerController`, touch logic in `Interactable`, effects in the children, data in `CrystalData`, level control in `LevelManager` | **Single responsibility** |
| 6 | `protected` for fields the children need | `Interactable.cs` → `protected int amount`, `protected bool destroyAfterUse` (used in all children) | **protected** |

## How it works in one sentence
When the player touches an object, `Interactable.Touch()` calls `Apply(player)`; because `Apply` is abstract, the object's own class decides what happens (damage, heal or speed), and every value change goes through the guarded `Health` / `MoveSpeed` setters.
