using Gamenator.Modifiers.Enums;

namespace Gamenator.Modifiers.Data
{
    public abstract class ModifierDataBuff : ModifierData<ModifierBuffType>
    {
        public override string ToString()
        {
            return "buff";
        }
    }
}
