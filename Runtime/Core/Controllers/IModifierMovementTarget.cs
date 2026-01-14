namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Minimal movement contract for speed-altering modifiers.
    /// </summary>
    public interface IModifierMovementTarget
    {
        float MovementSpeed { get; set; }
    }
}
