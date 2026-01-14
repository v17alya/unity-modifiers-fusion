using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Controllers
{
    public class ModifiersManager : MonoBehaviour
    {
        [SerializeField] private ModifierEffectsController _modifierEffectsController;
        [SerializeField] private ModifierBuffsController _modifierBuffsController;
        private Dictionary<Type, IModifierController> _controllers;

        public event Action<IModifierController, IModifierData, uint, bool> ModifierActivateRequested;
        public event Action<IModifierController, uint, bool> AllModifiersDeactivateRequested;

        /// <summary>
        /// Called by client code to activate a modifier on this player.
        /// </summary>
        /// <param name="data">Modifier data to activate.</param>
        /// <param name="sender">Who initiated the activation.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the activation.</param>
        public void ActivateModifier(IModifierData data, NetworkId sender, bool notifyOthers)
        {
            Debug.Log("ModifiersManager.ActivateModifier()");

            GetController(data).ActivateModifier(data.Id, sender, notifyOthers);
        }

        /// <summary>
        /// Deactivates all currently active modifiers on this player.
        /// </summary>
        /// <param name="sender">Who initiated the deactivation.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        public void DeactivateAllModifiers(NetworkId sender, bool notifyOthers)
        {
            Debug.Log("ModifiersManager.DeactivateAllModifiers() removing all modifiers");
            foreach (var controller in _controllers.Values) controller.DeactivateAllModifiers(sender, notifyOthers);
        }

        /// <summary>
        /// Deactivates all currently active modifiers on this player.
        /// </summary>
        /// <param name="sender">Who initiated the deactivation.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        public void DeactivateAllModifiers(IModifierData data, NetworkId sender, bool notifyOthers)
        {
            Debug.Log("ModifiersManager.DeactivateAllModifiers() removing all modifiers by data type");
            GetController(data).DeactivateAllModifiers(sender, notifyOthers);
        }

        /// <summary>
        /// Deactivates all currently active modifiers on this player.
        /// </summary>
        /// <param name="sender">Who initiated the deactivation.</param>
        /// <param name="notifyOthers">Whether other clients should be notified about the deactivation.</param>
        public void DeactivateAllModifiers<TData, TSubgroup, TConfig>(NetworkId sender, bool notifyOthers)
            where TData : ModifierData<TSubgroup>
            where TSubgroup : Enum
            where TConfig : ModifierControllerConfig<TData>
        {
            Debug.Log("ModifiersManager.DeactivateAllModifiers() removing all modifiers by data type");
            GetController<TData, TSubgroup, TConfig>().DeactivateAllModifiers(sender, notifyOthers);
        }

        public IModifierController GetController(IModifierData data)
        {
            if (data == null) return null;

            var kvp = _controllers
                .FirstOrDefault(x => x.Key.IsAssignableFrom(data.GetType()));

            if (kvp.Value == null)
                throw new KeyNotFoundException(
                    $"No found controller by type {data.GetType().Name}");

            return kvp.Value;
        }

        public ModifierController<TData, TConfig> GetController<TData, TSubgroup, TConfig>()
            where TData : ModifierData<TSubgroup>
            where TSubgroup : Enum
            where TConfig : ModifierControllerConfig<TData>
        {
            return (ModifierController<TData, TConfig>)_controllers[typeof(TData)];
        }

        #region UNITY CALLBACKS
        private void Awake()
        {
            _controllers = new Dictionary<Type, IModifierController>
            {
                [typeof(ModifierDataEffect)] = _modifierEffectsController,
                [typeof(ModifierDataBuff)] = _modifierBuffsController,
            };

            _modifierEffectsController.ModifierActivateRequested += (data, sender, notifyOthers) =>
                ModifierActivateRequested?.Invoke(_modifierEffectsController, data, sender.Raw, notifyOthers);
            _modifierBuffsController.ModifierActivateRequested += (data, sender, notifyOthers) =>
                ModifierActivateRequested?.Invoke(_modifierBuffsController, data, sender.Raw, notifyOthers);

            _modifierEffectsController.AllModifiersDeactivateRequested += (sender, notifyOthers) =>
                AllModifiersDeactivateRequested?.Invoke(_modifierEffectsController, sender.Raw, notifyOthers);
            _modifierBuffsController.AllModifiersDeactivateRequested += (sender, notifyOthers) =>
                AllModifiersDeactivateRequested?.Invoke(_modifierBuffsController, sender.Raw, notifyOthers);
        }

        private void OnDestroy()
        {
            ModifierActivateRequested = null;
            AllModifiersDeactivateRequested = null;
        }
        #endregion
    }
}
