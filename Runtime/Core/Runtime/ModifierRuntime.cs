using System;
using System.Collections;
using System.Collections.Generic;
using Gamenator.Modifiers.Data;
using Gamenator.Modifiers.ModifierLogic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Gamenator.Modifiers.Runtime
{
    /// <summary>
    /// Loads prefabs (Addressables), spawns logic &amp; visuals and disposes
    /// them again. 100 % network-agnostic. The <see cref="ModifierController"/>
    /// just tells it *when* to activate / deactivate.
    /// </summary>
    public sealed class ModifierRuntime<TData> : IDisposable where TData : IModifierData
    {
        /* ───── events ─────────────────────────────────────────── */
        public event Action<TData> Activated;      // prefab + logic ready
        public event Action<TData> Deactivated;    // removed by controller
        public event Action<TData> Expired;        // duration reached

        /* ───── ctor ───────────────────────────────────────────── */
        public ModifierRuntime(MonoBehaviour host) => _host = host;

        /* ───── public API ─────────────────────────────────────── */
        public bool IsActive(ushort id) => _entries.ContainsKey(id);
        public void Activate(ushort id, TData data) => Add(id, data);
        public void Deactivate(ushort id) => Remove(id);
        public void DeactivateAll() => RemoveAll();

        public void Dispose()
        {
            Activated = null;
            Deactivated = null;
            Expired = null;
        }

        /* ───── internals ──────────────────────────────────────── */
        private readonly MonoBehaviour _host;
        private readonly Dictionary<ushort, Entry> _entries = new();
        private readonly Dictionary<ushort, Coroutine> _loads = new();

        private void Add(ushort id, TData data)
        {
            if (_entries.ContainsKey(id) || _loads.ContainsKey(id)) return;
            _loads[id] = _host.StartCoroutine(LoadAndActivate(id, data));
        }

        private void Remove(ushort id)
        {
            if (_loads.TryGetValue(id, out var c))
            {
                _host.StopCoroutine(c);
                _loads.Remove(id);
            }

            if (_entries.TryGetValue(id, out var e))
            {
                e.Logic?.OnDeactivated();
                _entries.Remove(id);
                Deactivated?.Invoke(e.Data);
            }
        }

        private void RemoveAll()
        {
            foreach (ushort id in new List<ushort>(_entries.Keys)) Remove(id);
            foreach (ushort id in new List<ushort>(_loads.Keys)) Remove(id);
        }

        private IEnumerator LoadAndActivate(ushort id, TData data)
        {
            /* ---- 1. optional Addressables load ----------------- */
            UnityEngine.Object visual = null;
            if (data.PrefabReference != null)
            {
                var handle = LoadAssetAsyncIfValid<UnityEngine.Object>(data.PrefabReference);
                yield return handle;
                if (!handle.IsValid()) { _loads.Remove(id); yield break; }
                visual = handle.Result;
                handle.ReleaseHandleOnCompletion();
            }

            /* ---- 2. logic controller --------------------------- */
            var logic = data.CreateLogic();
            logic.OnActivated(_host.gameObject, visual);

            _entries[id] = new Entry { Data = data, Visual = visual, Logic = logic };
            _loads.Remove(id);
            Activated?.Invoke(data);

            /* ---- 3. timed expiry (host only) ------------------- */
            if (data.Duration <= 0f) yield break;
            yield return new WaitForSeconds(data.Duration);
            Expired?.Invoke(data);         // controller will react and call Deactivate(id)
        }

        /* ---- entry --------------------------------------------------- */
        private sealed class Entry
        {
            public TData Data = default!;
            public UnityEngine.Object Visual;
            public IModifierLogic<IModifierData> Logic = default!;
        }

        public static AsyncOperationHandle<TObject> LoadAssetAsyncIfValid<TObject>(AssetReference assetReference)
        {
            AsyncOperationHandle op = assetReference.OperationHandle;
            AsyncOperationHandle<TObject> handle = default(AsyncOperationHandle<TObject>);

            if (assetReference.IsValid() && op.IsValid())
            {
                // Increase the usage counter & Convert.
                Addressables.ResourceManager.Acquire(op);
                handle = op.Convert<TObject>();
            }
            else
            {

                handle = assetReference.LoadAssetAsync<TObject>();
            }

            return handle;
        }
    }
}
