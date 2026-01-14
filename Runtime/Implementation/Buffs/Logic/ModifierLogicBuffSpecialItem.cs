using UnityEngine;
using Gamenator.Modifiers.Data;
using Gamenator.Modifiers.Controllers;

namespace Gamenator.Modifiers.ModifierLogic
{
    /// <summary>
    /// When activated, asks the player's SpecialItemHandler to spawn the item;
    /// when deactivated, removes it.
    /// </summary>
    public class ModifierLogicBuffSpecialItem : IModifierLogic<ModifierDataBuffSpecialItem>
    {
        private GameObject _owner;

        public ModifierLogicBuffSpecialItem(ModifierDataBuffSpecialItem data)
        {
            Data = data;
        }

        public ModifierDataBuffSpecialItem Data { get; private set; }

        public void OnActivated(GameObject owner, Object loadedAsset)
        {
            Debug.Log($"SpecialItemModifierLogic.OnActivated() spawning {Data.ItemClass} of type {Data.ItemType}");

            _owner = owner;
            var player = owner.GetComponent<IModifierPlayer>();
            if (player == null || !player.IsValid)
            {
                Debug.LogWarning("SpecialItemModifierLogic.OnActivated() no player");
                return;
            }
            var handler = player.SpecialItemHandler;
            if (handler == null)
            {
                Debug.LogWarning("SpecialItemModifierLogic.OnActivated() no SpecialItemHandler");
                return;
            }

            // Use your existing API to spawn the item at the right spot
            var prefab = loadedAsset as GameObject;
            if (prefab == null)
            {
                Debug.LogWarning("SpecialItemModifierLogic.OnActivated() loadedAsset is not a GameObject");
                return;
            }

            var go = handler.CreateItem(Data.ItemClass, Data.ItemType, prefab);
            if (go != null)
            {
                // apply offset/rotation if needed
                go.transform.localPosition += Data.Offset;
                go.transform.localRotation = Quaternion.Euler(Data.RotationEuler);
                go.transform.localScale = Vector3.Scale(go.transform.localScale, Data.ScaleMultiplier);
            }
        }

        public void OnDeactivated()
        {
            Debug.Log($"SpecialItemModifierLogic.OnDeactivated() removing {Data.ItemClass}");

            // Remove the item when the modifier ends
            // (calls your SpecialItemHandler internally)
            var player = _owner.GetComponent<IModifierPlayer>();
            if (player == null || !player.IsValid) return;
            var handler = player.SpecialItemHandler;
            handler?.DestroyItem(Data.ItemClass);
        }
    }
}
