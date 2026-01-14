using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Config
{
    [CreateAssetMenu(
     menuName = "ModifierSystem/Effects/ModifierControllerConfigEffect",
     fileName = "ModifierControllerConfigEffect")]
    public class ModifierControllerConfigEffect : ModifierControllerConfig<ModifierDataEffect>
    {
    }
}
