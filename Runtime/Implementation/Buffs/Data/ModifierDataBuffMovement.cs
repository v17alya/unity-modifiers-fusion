using Gamenator.Modifiers.ModifierLogic;
using UnityEngine;

namespace Gamenator.Modifiers.Data
{
    [CreateAssetMenu(menuName = "Modifiers/Buffs/Movement Modifier")]
    public class ModifierDataBuffMovement : ModifierDataBuff
    {
        public float SpeedMultiplier = 1.5f;

        public override IModifierLogic<IModifierData> CreateLogic()
        {
            return new ModifierLogicBuffMovement(this);
        }
    }
}
