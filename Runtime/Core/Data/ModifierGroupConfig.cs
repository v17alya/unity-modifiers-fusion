using UnityEngine;

namespace Gamenator.Modifiers.Config
{
    /// <summary>
    /// ScriptableObject defining different additional modifiers settings for specific group.
    /// </summary>
    [CreateAssetMenu(
        menuName = "ModifierSystem/ModifierGroupConfig",
        fileName = "ModifierGroupConfig")]
    public class ModifierGroupConfig : ScriptableObject
    {
        /// <summary>
        /// Gets the default color applied to the modifier's visual elements.
        /// </summary>
        [field: SerializeField] public Color ModifierColor { get; private set; }
    }
}
