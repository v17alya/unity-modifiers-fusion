using Gamenator.Modifiers.Config;
using Gamenator.Modifiers.ModifierLogic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Gamenator.Modifiers.Data
{
    public interface IModifierData
    {
        /// <summary>Unique identifier for this modifier.</summary>
        public ushort Id { get; }

        /// <summary>Human-readable name.</summary>
        public string Name { get; }

        /// <summary>Description.</summary>
        public string Description { get; }

        /// <summary>Duration in seconds; zero means infinite.</summary>
        public float Duration { get; }

        public bool ShowInMenu { get; }

        /// <summary>Subgroup enum for this modifier.</summary>
        public int SubGroup { get; }

        /// <summary>Optional prefab to load when applying.</summary>
        public AssetReference PrefabReference { get; }

        /// <summary>
        /// Optional config that define how modifier effects should be spawned and rendered.
        /// </summary>
        public ModifierEffectSpawnerConfig ModifierEffectSpawnerConfig { get; }

        /// <summary>
        /// Optional config for modifier.
        /// </summary>
        public ModifierGroupConfig ModifierGroupConfig { get; }

        /// <summary>
        /// Creates the logic controller for this modifier.
        /// Must return something convertible to IModifierLogic<ModifierData, Object>.
        /// </summary>
        public IModifierLogic<IModifierData> CreateLogic();
    }

    public abstract partial class ModifierData<TSubgroup> : ScriptableObject, IModifierData
        where TSubgroup : System.Enum
    {
        [field: SerializeField] public ushort Id { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public float Duration { get; private set; }
        [field: SerializeField] public bool ShowInMenu { get; private set; } = true;
        [field: SerializeField] public TSubgroup SubGroup { get; private set; }
        [field: SerializeField] public AssetReference PrefabReference { get; private set; }
        [field: SerializeField] public ModifierEffectSpawnerConfig ModifierEffectSpawnerConfig { get; private set; }
        [field: SerializeField] public ModifierGroupConfig ModifierGroupConfig { get; private set; }

        int IModifierData.SubGroup
        {
            get
            {
                int typeToken = typeof(TSubgroup).MetadataToken;
                int value = System.Convert.ToInt32(SubGroup);
                unchecked
                {
                    return (typeToken << 16) | (value & 0xFFFF);
                }
            }
        }

        public abstract IModifierLogic<IModifierData> CreateLogic();

        public override string ToString()
        {
            return Name + " modifier";
        }

        private void OnEnable()
        {
#if UNITY_EDITOR
            Validate();
#endif
        }
    }
}
