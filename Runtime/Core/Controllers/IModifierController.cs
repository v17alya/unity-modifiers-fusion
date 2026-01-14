using System.Collections.Generic;
using Fusion;
using Gamenator.Modifiers.Config;

namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Defines methods for activating and deactivating modifiers on networked entities,
    /// using modifier IDs and subgroup filters.
    /// </summary>
    public interface IModifierController
    {
        /// <summary>
        /// Configuration settings for spawning and rendering modifier effects.
        /// </summary>
        IModifierControllerConfig ModifierControllerConfig { get; }

        /// <summary>
        /// Requests activation of a modifier identified by <paramref name="modifierId"/>
        /// on behalf of <paramref name="sender"/>.
        /// </summary>
        /// <param name="modifierId">Identifier of the modifier to activate.</param>
        /// <param name="sender">Network ID of the entity initiating the request.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        void ActivateModifier(ushort modifierId, NetworkId sender, bool notifyOthers);

        /// <summary>
        /// Requests deactivation of a specific modifier.
        /// </summary>
        /// <param name="modifierId">Identifier of the modifier to deactivate.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        void DeactivateModifier(ushort modifierId, bool notifyOthers);

        /// <summary>
        /// Deactivates all modifiers associated with the given <paramref name="sender"/>.
        /// </summary>
        /// <param name="sender">Network ID of the entity whose modifiers will be cleared.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        void DeactivateAllModifiers(NetworkId sender, bool notifyOthers);

        /// <summary>
        /// Deactivates modifiers within a specific subgroup for a given <paramref name="sender"/>.
        /// </summary>
        /// <param name="subgroup">Subgroup identifier to filter which modifiers to deactivate.</param>
        /// <param name="sender">Network ID of the entity requesting deactivation.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        void DeactivateModifiersBySubgroup(int subgroup, NetworkId sender, bool notifyOthers);

        /// <summary>
        /// Deactivates modifiers within any of the specified <paramref name="subgroups"/>
        /// for the given <paramref name="sender"/>.
        /// </summary>
        /// <param name="subgroups">Collection of subgroup identifiers to filter modifiers.</param>
        /// <param name="sender">Network ID of the entity requesting deactivation.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        void DeactivateModifiersBySubgroups(IEnumerable<int> subgroups, NetworkId sender, bool notifyOthers);
    }
}
