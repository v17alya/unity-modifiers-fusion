using Fusion;
using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.Data;

namespace Gamenator.Modifiers.Controllers
{
    public abstract partial class ModifierController<TData, TConfig> : NetworkBehaviour, IModifierController
        where TData : IModifierData
        where TConfig : IModifierControllerConfig
    {
        #region Networked Fields

        [Networked, Capacity(4)]
        public NetworkLinkedList<ushort> ActiveModifiers { get; }

        #endregion
    }
}
