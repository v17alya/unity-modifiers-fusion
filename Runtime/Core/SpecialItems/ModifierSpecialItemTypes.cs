namespace Gamenator.Modifiers.SpecialItems
{
    /// <summary>
    /// High-level categories for special items spawned by modifiers.
    /// Extend this enum to match your game's item taxonomy.
    /// </summary>
    public enum ModifierSpecialItemType
    {
        None = 0,
        Custom = 1
    }

    /// <summary>
    /// Specific special item identifiers used by your spawning logic.
    /// Extend this enum to match your game's items.
    /// </summary>
    public enum ModifierSpecialItemClass
    {
        None = 0,
        Custom = 1
    }
}
