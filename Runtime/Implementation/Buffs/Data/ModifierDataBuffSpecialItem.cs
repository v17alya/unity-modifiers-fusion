using Gamenator.Modifiers.ModifierLogic;
using Gamenator.Modifiers.SpecialItems;
using UnityEngine;

namespace Gamenator.Modifiers.Data
{
    [CreateAssetMenu(menuName = "Modifiers/Buffs/Special Item")]
    public class ModifierDataBuffSpecialItem : ModifierDataBuff
    {
        [Tooltip("Item type category used by your special item handler.")]
        public ModifierSpecialItemType ItemType;

        [Tooltip("Specific item identifier used by your special item handler.")]
        public ModifierSpecialItemClass ItemClass;

        public Vector3 Offset;
        public Vector3 RotationEuler;
        public Vector3 ScaleMultiplier;

        public override IModifierLogic<IModifierData> CreateLogic()
        {
            return new ModifierLogicBuffSpecialItem(this);
        }
    }
}
