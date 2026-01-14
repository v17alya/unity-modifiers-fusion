using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Gamenator.Modifiers.Config
{
    /// <summary>
    /// ScriptableObject defining how modifier effects should be spawned and rendered.
    /// Includes beam visuals, impact effects, optional tint, and sound settings.
    /// </summary>
    [CreateAssetMenu(
        menuName = "ModifierSystem/ModifierEffectSpawnerConfig",
        fileName = "ModifierEffectSpawnerConfig")]
    public class ModifierEffectSpawnerConfig : ScriptableObject
    {
        [Header("Beam Settings")]
        /// <summary>
        /// Reference to the prefab used for the beam's line renderer.
        /// </summary>
        public AssetReference BeamLineRendererPrefab;

        /// <summary>
        /// Reference to the prefab placed at the start point of the beam.
        /// </summary>
        public AssetReference BeamStartPrefab;

        /// <summary>
        /// Reference to the prefab placed at the end point of the beam.
        /// </summary>
        public AssetReference BeamEndPrefab;

        [Header("Impact Settings")]
        /// <summary>
        /// Reference to the particle effect prefab shown when a dash impact occurs.
        /// </summary>
        public AssetReference DashEffectPrefab;

        /// <summary>
        /// Reference to the prefab for the ending particle effect on impact.
        /// </summary>
        public AssetReference EndParticlePrefab;

        /// <summary>
        /// Reference to the prefab for general spawn particle effects.
        /// </summary>
        public AssetReference SpawnParticlePrefab;

        [Header("Beam Parameters")]
        /// <summary>
        /// Offset distance to apply at the beam's end point.
        /// </summary>
        public float BeamEndOffset;

        /// <summary>
        /// Speed at which the beam texture scrolls along its length.
        /// </summary>
        public float TextureScrollSpeed;

        /// <summary>
        /// Scale factor applied to the beam texture's length.
        /// </summary>
        public float TextureLengthScale;

        [Header("Optional Tint")]
        /// <summary>
        /// Optional color tint applied to the beam and related effects.
        /// </summary>
        public Color BeamColor;

        [Header("Sound Settings")]
        /// <summary>
        /// Reference to the audio asset played when spawning a modifier effect.
        /// </summary>
        public AssetReference SoundEffect;
    }
}
