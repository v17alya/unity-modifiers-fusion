using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Config
{
    [CreateAssetMenu(
        menuName = "ModifierSystem/Buffs/ModifierControllerConfigBuff",
        fileName = "ModifierControllerConfigBuff")]
    public class ModifierControllerConfigBuff : ModifierControllerConfig<ModifierDataBuff>
    {
    }
}
