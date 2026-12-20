// INTERFACE: a contract. Every class that implements it promises to have ResetState().
// Used by PlayerController and Interactable, so LevelManager can restart all of them the same way.
public interface IResettable
{
    void ResetState();
}
