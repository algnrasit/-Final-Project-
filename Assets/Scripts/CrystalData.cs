// DATA CLASS: a normal C# class (NOT a MonoBehaviour).
// It only stores information about one crystal pickup.
public class CrystalData
{
    // Private fields: nobody outside this class can change them directly.
    private string crystalName;
    private int healAmount;

    // Read-only properties: other classes can read the values, but not change them.
    public string CrystalName
    {
        get { return crystalName; }
    }

    public int HealAmount
    {
        get { return healAmount; }
    }

    // Constructor with parameters: used with "new CrystalData(...)".
    public CrystalData(string crystalName, int healAmount)
    {
        this.crystalName = crystalName;

        // Guard: a crystal must never heal a negative amount.
        if (healAmount < 0)
        {
            healAmount = 0;
        }
        this.healAmount = healAmount;
    }
}
