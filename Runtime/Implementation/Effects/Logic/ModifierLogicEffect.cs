using Gamenator.Modifiers.Data;
using Gamenator.Modifiers.Enums;
using Gamenator.Modifiers.Controllers;
using UnityEngine;

namespace Gamenator.Modifiers.ModifierLogic
{
    public class ModifierLogicEffect : ModifierLogicEffectBase<ModifierDataEffect>
    {
        private GameObject _spawnedEffect;

        public ModifierLogicEffect(ModifierDataEffect data)
        {
            Data = data;
        }

        public override ModifierDataEffect Data { get; }

        public override void OnActivated(GameObject owner, Object loadedAsset)
        {
            Debug.Log($"ModifierLogicEffect.OnActivated() applying effect for modifier {Data.Id}");

            var player = owner.GetComponent<IModifierPlayer>();
            if (player == null || !player.IsValid)
            {
                Debug.LogWarning("ModifierLogicEffect.OnActivated() no player");
                return;
            }

            if (loadedAsset == null)
            {
                Debug.LogWarning("ModifierLogicEffect.OnActivated() loadedAsset is null");
                return;
            }

            var parent = Data.SubGroup switch
            {
                ModifierEffectType.HeadItem => player.HeadTransform.parent,
                ModifierEffectType.BodyItem => player.BodyTransform,
                ModifierEffectType.ModelItem => player.ModelTransform,
                ModifierEffectType.ArmItem => player.LeftArmTransform,
                ModifierEffectType.LegItem => player.LeftLegTransform,
                _ => owner.transform
            };

            var obj = MonoBehaviour.Instantiate(loadedAsset) as GameObject;
            if (obj == null)
            {
                Debug.LogWarning("ModifierLogicEffect.OnActivated() loadedAsset is not a GameObject");
                return;
            }
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = Data.Offset;
            obj.transform.localRotation = Quaternion.Euler(Data.RotationEuler);
            obj.transform.localScale = Data.Scale;
            _spawnedEffect = obj;
        }

        public override void OnDeactivated()
        {
            Debug.Log("ModifierLogicEffect.OnDeactivated() removing effect");

            if (_spawnedEffect == null || !_spawnedEffect) return;
            MonoBehaviour.Destroy(_spawnedEffect);
        }
    }
}
