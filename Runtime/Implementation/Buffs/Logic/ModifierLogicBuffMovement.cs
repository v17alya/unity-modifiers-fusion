using Gamenator.Modifiers.Controllers;
using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.ModifierLogic
{
    public abstract class ModifierLogicBuff<TData> : IModifierLogic<TData>
        where TData : IModifierData
    {
        public abstract TData Data { get; }

        public abstract void OnActivated(GameObject owner, Object instance);
        public abstract void OnDeactivated();
    }

    public class ModifierLogicBuffMovement : ModifierLogicBuff<ModifierDataBuffMovement>
    {
        private readonly float _mult;
        private float _origSpeed;
        private IModifierMovementTarget _target;

        public ModifierLogicBuffMovement(ModifierDataBuffMovement data)
        {
            Data = data;
            _mult = data.SpeedMultiplier;
        }

        public override ModifierDataBuffMovement Data { get; }

        public override void OnActivated(GameObject owner, Object loadedAsset)
        {
            Debug.Log($"ModifierLogicBuffMovement.OnActivated() applying speed multiplier {_mult} for modifier {Data.Id}");
            _target = owner.GetComponent<IModifierMovementTarget>();
            if (_target == null)
            {
                Debug.LogWarning("ModifierLogicBuffMovement.OnActivated() no movement target found");
                return;
            }

            _origSpeed = _target.MovementSpeed;
            _target.MovementSpeed = _origSpeed * _mult;
        }

        public override void OnDeactivated()
        {
            Debug.Log("ModifierLogicBuffMovement.OnDeactivated() restoring original speed");
            if (_target == null) return;
            _target.MovementSpeed = _origSpeed;
        }
    }
}
