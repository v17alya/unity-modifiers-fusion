using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Config
{
    /// <summary>
    /// Configuration interface for modifier controller settings.
    /// Provides the necessary effect spawner configuration and default color for a modifier.
    /// </summary>
    public interface IModifierControllerConfig
    {
        /// <summary>
        /// Gets the configuration for spawning modifier effects, including beam and impact settings.
        /// </summary>
        ModifierEffectSpawnerConfig ModifierEffectSpawnerConfig { get; }

        /// <summary>
        /// Gets the configuration for modifier groups.
        /// </summary>
        ModifierGroupConfig ModifierGroupConfig { get; }
    }

    public abstract class ModifierControllerConfig<TData> : ScriptableObject, IModifierControllerConfig
        where TData : IModifierData
    {
        [field: SerializeField] public ModifierEffectSpawnerConfig ModifierEffectSpawnerConfig { get; private set; }
        [field: SerializeField] public ModifierGroupConfig ModifierGroupConfig { get; private set; }
    }
}
