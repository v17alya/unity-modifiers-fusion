using Gamenator.Modifiers.Enums;
using Gamenator.Modifiers.ModifierLogic;
using UnityEngine;

namespace Gamenator.Modifiers.Data
{
    [CreateAssetMenu(menuName = "Modifiers/Effects/Effect Modifier")]
    public class ModifierDataEffect : ModifierData<ModifierEffectType>
    {
        public Vector3 Offset;
        public Vector3 RotationEuler;
        public Vector3 Scale;

        public override IModifierLogic<IModifierData> CreateLogic()
        {
            return new ModifierLogicEffect(this);
        }

        public override string ToString()
        {
            return "effect";
        }
    }
}
