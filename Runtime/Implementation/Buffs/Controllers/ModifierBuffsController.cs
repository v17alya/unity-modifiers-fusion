using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.Data;

namespace Gamenator.Modifiers.Controllers
{
    public class ModifierBuffsController : ModifierController<ModifierDataBuff, ModifierControllerConfigBuff>
    {
        public override string ToString()
        {
            return "buffs";
        }
    }
}
