using UnityEngine;
using Gamenator.Modifiers.Config;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Collections;

namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Handles instantiation of buff-activation visual effects
    /// using Addressables and settings from BuffEffectConfig.
    /// </summary>
    public class ModifierEffectSpawner
    {
        private readonly IModifierPlayer _player;

        public ModifierEffectSpawner(IModifierPlayer player)
        {
            _player = player;
        }

        public void SpawnEffect(Vector3 end, Vector3 startShotPos, Vector3 endShotPos, ModifierEffectSpawnerConfig entry)
        {
            if (_player == null || !_player.IsValid)
            {
                return;
            }

            SpawnSoundEffect(entry);
            SpawnEndEffect(entry, end);
            SpawnImpact(entry, end);
            if (startShotPos == endShotPos) return;
            SpawnBeam(entry, startShotPos, endShotPos);
        }

        private void SpawnBeam(ModifierEffectSpawnerConfig entry, Vector3 start, Vector3 end)
        {
            // 1) Beam Start
            entry.BeamStartPrefab
                 .InstantiateAsync(start, Quaternion.identity)
                 .Completed += handle => OnBeamPartReady(handle);

            // 2) Beam End
            entry.BeamEndPrefab
                 .InstantiateAsync(end, Quaternion.identity)
                 .Completed += handle => OnBeamPartReady(handle);

            // 3) Beam LineRenderer
            entry.BeamLineRendererPrefab
                 .InstantiateAsync()
                 .Completed += handle =>
                 {
                     var go = handle.Result;
                     var line = go.GetComponent<LineRenderer>();
                     line.positionCount = 2;
                     line.startColor = entry.BeamColor;
                     line.endColor = entry.BeamColor;
                     line.SetPosition(0, start);
                     line.SetPosition(1, end);

                     float distance = Vector3.Distance(start, end);
                     var mat = line.sharedMaterial;
                     mat.mainTextureScale = new Vector2(distance / entry.TextureLengthScale, 1);

                     _player.StartCoroutine(DestroyAddressable(go, 0.1f));
                 };
        }

        private void OnBeamPartReady(AsyncOperationHandle<GameObject> handle)
        {
            var go = handle.Result;
            _player.StartCoroutine(DestroyAddressable(go, 0.1f));
        }

        private IEnumerator DestroyAddressable(GameObject instance, float delay)
        {
            yield return new WaitForSeconds(delay);
            Addressables.ReleaseInstance(instance);
        }

        private void SpawnEndEffect(ModifierEffectSpawnerConfig entry, Vector3 pos)
        {
            entry.SpawnParticlePrefab.InstantiateAsync(_player.ModelTransform)
               .Completed += handle =>
               {
                   var ps = handle.Result.GetComponent<ParticleSystem>();
                   if (ps != null && ps)
                   {
                       ps.transform.position = pos;
                       ps?.Play();
                       _player.StartCoroutine(DestroyAddressable(handle.Result, ps.main.duration));
                   }
               };
        }

        private void SpawnImpact(ModifierEffectSpawnerConfig entry, Vector3 end)
        {
            // Dash effect at origin point
            entry.DashEffectPrefab.InstantiateAsync()
                .Completed += handle =>
                {
                    var ps = handle.Result.GetComponent<ParticleSystem>();
                    if (ps != null && ps) ps.transform.position = end;
                    ps?.Play();
                    _player.StartCoroutine(DestroyAddressable(handle.Result, ps.main.duration));
                };

            // End particle at target
            entry.EndParticlePrefab.InstantiateAsync()
                .Completed += handle =>
                {
                    var ps = handle.Result.GetComponent<ParticleSystem>();
                    if (ps != null && ps) ps.transform.position = end;
                    ps?.Play();
                    _player.StartCoroutine(DestroyAddressable(handle.Result, ps.main.duration));
                };
        }

        private void SpawnSoundEffect(ModifierEffectSpawnerConfig entry)
        {
            entry.SoundEffect.InstantiateAsync(_player.PlayerTransform)
               .Completed += handle =>
               {
                   var audioSource = handle.Result.GetComponent<AudioSource>();
                   var duration = audioSource != null && audioSource.clip != null ? audioSource.clip.length : 0f;
                   _player.StartCoroutine(DestroyAddressable(handle.Result, duration));
               };
        }
    }
}
