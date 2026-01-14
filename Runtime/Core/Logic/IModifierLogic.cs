using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.ModifierLogic
{
    /// <summary>
    /// Plain‐C# controller for modifier behavior.
    /// </summary>
    public interface IModifierLogic<out TData>
        where TData : IModifierData
        //where TSubgroup : System.Enum
    {
        /// The concrete ModifierData driving this modifier.
        TData Data { get; }

        /// <summary>
        /// Called once on modifier activation.
        /// </summary>
        /// <param name="owner">The player GameObject.</param>
        /// <param name="instance">Instantiated effect (could be GameObject, ParticleSystem, etc.).</param>
        void OnActivated(GameObject owner, Object instance);

        /// <summary>
        /// Called once on modifier deactivation/expiry.
        /// </summary>
        void OnDeactivated();
    }
}
