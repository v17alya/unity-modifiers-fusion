using Fusion;
using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Controllers
{
    public abstract partial class ModifierController<TData, TConfig> : NetworkBehaviour, IModifierController
        where TData : IModifierData
        where TConfig : IModifierControllerConfig
    {
        #region Fusion Methods

        public override void Spawned()
        {
            Debug.Log("ModifiersManager.Spawned() called");
        }

        public override void Render()
        {
            // Handle newly added modifiers
            foreach (ushort id in ActiveModifiers)
                if (!_previousModifiers.Contains(id))
                    _runtime.Activate(id, _database.GetModifierData(id));

            // Handle removed modifiers
            foreach (ushort id in _previousModifiers)
                if (!ActiveModifiers.Contains(id))
                    _runtime.Deactivate(id);

            // Update snapshot
            _previousModifiers.Clear();
            _previousModifiers.AddRange(ActiveModifiers);
        }

        #endregion
    }
}
