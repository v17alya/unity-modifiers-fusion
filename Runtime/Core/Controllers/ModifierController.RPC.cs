using System.Linq;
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
        #region RPCs

        [Rpc(RpcSources.All, RpcTargets.All)]
        private void RPC_RequestActivate(ushort modifierId, NetworkId sender, bool notifyOthers)
        {
            Debug.Log($"ModifiersManager.RPC_RequestActivate() modifierId={modifierId} " + ActiveModifiers.Contains(modifierId));
            var newData = _database.GetModifierData(modifierId);
            ModifierActivateRequested?.Invoke(newData, sender, notifyOthers);
            if (!HasStateAuthority) return;
            if (ActiveModifiers.Contains(modifierId)) return;

            // --- Remove any modifier in the same subgroup ---
            if (newData != null)
            {
                foreach (var existingId in ActiveModifiers.ToArray())
                {
                    var existingData = _database.GetModifierData(existingId);
                    if (existingData != null && existingData.SubGroup.Equals(newData.SubGroup))
                    {
                        RemoveNetworkModifier(existingId);
                        Debug.Log($"ModifiersManager.RPC_RequestActivate() removed conflicting modifier {existingId} from subgroup {newData.SubGroup}");
                    }
                }
            }

            // --- Now add the new modifier ---
            if (TryAddNetworkModifier(modifierId))
            {
            }
        }

        [Rpc(RpcSources.All, RpcTargets.All)]
        private void RPC_RequestDeactivateAll(NetworkId sender, bool notifyOthers)
        {
            Debug.Log($"ModifiersManager.RPC_RequestDeactivateAll() ");
            AllModifiersDeactivateRequested?.Invoke(sender, notifyOthers);
            if (!HasStateAuthority) return;
        }

        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        private void RPC_RequestDeactivate(ushort modifierId, bool notifyOthers)
        {
            Debug.Log($"ModifiersManager.RPC_RequestDeactivate() modifierId={modifierId}");

            TryRemoveNetworkModifier(modifierId);
        }

        #endregion
    }
}
