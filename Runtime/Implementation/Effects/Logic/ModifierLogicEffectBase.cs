using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.ModifierLogic
{
    /// <summary>
    /// Abstract class for modifier effect.
    /// </summary>
    public abstract class ModifierLogicEffectBase<TData> : IModifierLogic<TData>
        where TData : IModifierData
    {
        public abstract TData Data { get; }

        public abstract void OnActivated(GameObject owner, Object instance);
        public abstract void OnDeactivated();
    }
}
