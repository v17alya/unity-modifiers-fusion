using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.Data;

namespace Gamenator.Modifiers.Controllers
{
    public class ModifierEffectsController : ModifierController<ModifierDataEffect, ModifierControllerConfigEffect>
    {
        public override string ToString()
        {
            return "effects";
        }
    }
}
