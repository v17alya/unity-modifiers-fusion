using System.Collections;
using Gamenator.Modifiers.SpecialItems;
using UnityEngine;

namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Minimal player abstraction required by the modifier package.
    /// </summary>
    public interface IModifierPlayer
    {
        bool IsValid { get; }

        Transform PlayerTransform { get; }
        Transform ModelTransform { get; }
        Transform HeadTransform { get; }
        Transform BodyTransform { get; }
        Transform LeftArmTransform { get; }
        Transform LeftLegTransform { get; }

        IModifierSpecialItemHandler SpecialItemHandler { get; }

        Coroutine StartCoroutine(IEnumerator routine);
    }

    /// <summary>
    /// Minimal interface for spawning/removing special items.
    /// </summary>
    public interface IModifierSpecialItemHandler
    {
        GameObject CreateItem(ModifierSpecialItemClass itemClass, ModifierSpecialItemType itemType, GameObject prefab);
        void DestroyItem(ModifierSpecialItemClass itemClass);
    }
}
