using System.Collections.Generic;
using Fusion;
using UnityEngine;
using Gamenator.Modifiers.ModifierLogic;
using Gamenator.Modifiers.Data;
using System;
using System.Linq;
using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.Runtime;

namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Synchronizes and renders active modifiers via a networked linked list,
    /// with cancellable load coroutines and clear region structure.
    /// </summary>
    public abstract partial class ModifierController<TData, TConfig> : NetworkBehaviour, IModifierController
        where TData : IModifierData
        where TConfig : IModifierControllerConfig
    {
        #region Local State

        private readonly List<ushort> _previousModifiers = new();
        private ModifierRuntime<TData> _runtime;
        private IModifierDatabase<TData> _database => IModifierDatabase<TData>.Instance;

        #endregion

        [field: SerializeField] public TConfig Config { get; private set; }
        public IReadOnlyCollection<TData> AllModifierData => _database.GetAllData();
        public IModifierControllerConfig ModifierControllerConfig => Config;

        #region Events
        public event Action<TData, NetworkId, bool> ModifierActivateRequested;
        public event Action<NetworkId, bool> AllModifiersDeactivateRequested;
        #endregion

        #region Public API

        /// <inheritdoc/>
        public void ActivateModifier(ushort modifierId, NetworkId sender, bool notifyOthers)
        {
            Debug.Log($"ModifiersController.ActivateModifier() requesting activation of modifier {modifierId}");
            if (ActiveModifiers.Contains(modifierId)) return;
            RPC_RequestActivate(modifierId, sender, notifyOthers);
        }

        /// <inheritdoc/>
        public void DeactivateModifier(ushort modifierId, bool notifyOthers)
        {
            Debug.Log($"ModifiersController.DeactivateModifier() requesting deactivation of modifier {modifierId}");
            RPC_RequestDeactivate(modifierId, notifyOthers);
        }

        /// <inheritdoc/>
        public void DeactivateAllModifiers(NetworkId sender, bool notifyOthers)
        {
            Debug.Log("ModifiersController.DeactivateAllModifiers() removing all modifiers");
            var wasDeactivated = false;
            foreach (var modifierId in ActiveModifiers.ToArray())
            {
                wasDeactivated = true;
                DeactivateModifier(modifierId, notifyOthers);
            }
            if (wasDeactivated) RPC_RequestDeactivateAll(sender, notifyOthers);
        }

        /// <inheritdoc/>
        public void DeactivateModifiersBySubgroup(int subgroup, NetworkId sender, bool notifyOthers)
        {
            Debug.Log($"ModifiersController.DeactivateModifiersBySubgroup() removing modifiers in subgroup {subgroup}");
            var wasDeactivated = false;
            foreach (var modifierId in ActiveModifiers.ToArray())
            {
                var data = _database.GetModifierData(modifierId);
                if (data != null && data.SubGroup.Equals(subgroup))
                {
                    wasDeactivated = true;
                    DeactivateModifier(modifierId, notifyOthers);
                }
            }
            if (wasDeactivated) RPC_RequestDeactivateAll(sender, notifyOthers);
        }

        /// <inheritdoc/>
        public void DeactivateModifiersBySubgroups(IEnumerable<int> subgroups, NetworkId sender, bool notifyOthers)
        {
            var set = new HashSet<int>(subgroups);
            var wasDeactivated = false;
            Debug.Log($"ModifiersController.DeactivateModifiersBySubgroups() removing modifiers in subgroups: {string.Join(",", set)}");
            foreach (var modifierId in ActiveModifiers.ToArray())
            {
                var data = _database.GetModifierData(modifierId);
                if (data != null && set.Contains(data.SubGroup))
                {
                    wasDeactivated = true;
                    DeactivateModifier(modifierId, notifyOthers);
                }
            }
            if (wasDeactivated) RPC_RequestDeactivateAll(sender, notifyOthers);
        }

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            _runtime = new ModifierRuntime<TData>(this);
            _runtime.Expired += d =>
            {
                if (HasStateAuthority) TryRemoveNetworkModifier(d.Id); // host keeps authority
            };
        }

        private void OnDestroy()
        {
            Debug.Log("ModifiersController.OnDestroy() Stopping all coroutines");
            StopAllCoroutines();
            ModifierActivateRequested = null;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Called by client code to try remove a modifier from network struct.
        /// </summary>
        private bool TryRemoveNetworkModifier(ushort modifierId)
        {
            Debug.Log($"ModifiersController.TryRemoveNetworkModifier() requesting removing of modifier {modifierId}");
            if (!HasStateAuthority) return false;
            RemoveNetworkModifier(modifierId);
            return true;
        }

        /// <summary>
        /// Called by client code to try add a modifier to network struct.
        /// </summary>
        private bool TryAddNetworkModifier(ushort modifierId)
        {
            Debug.Log($"ModifiersController.TryAddNetworkModifier() requesting adding of modifier {modifierId}");
            if (CheckModifierIsReseter(modifierId)) return false;
            if (!HasStateAuthority) return false;
            if (ActiveModifiers.Contains(modifierId)) return false;
            AddNetworkModifier(modifierId);
            return true;
        }

        /// <summary>
        /// Called by client code to try remove a modifier from network struct.
        /// </summary>
        private void RemoveNetworkModifier(ushort modifierId)
        {
            ActiveModifiers.Remove(modifierId);
            Debug.Log($"ModifiersController.RemoveNetworkModifier() modifier {modifierId} removed from ActiveModifiers");
        }

        /// <summary>
        /// Called by client code to try add a modifier to network struct.
        /// </summary>
        private void AddNetworkModifier(ushort modifierId)
        {
            ActiveModifiers.Add(modifierId);
            Debug.Log($"ModifiersController.AddNetworkModifier() modifier {modifierId} added to ActiveModifiers");
        }

        /// <summary>
        /// Check if modifier is reseter modifier by id (0 == reseter)
        /// </summary>
        /// <param name="modifierId">Id of modifier</param>
        /// <returns></returns>
        private bool CheckModifierIsReseter(ushort modifierId) => modifierId == 0;

        #endregion

        #region Nested Types

        private class ModifierEntry
        {
            public TData Data;
            public UnityEngine.Object LoadedAsset;
            public IModifierLogic<IModifierData> Logic;
        }

        #endregion
    }
}
