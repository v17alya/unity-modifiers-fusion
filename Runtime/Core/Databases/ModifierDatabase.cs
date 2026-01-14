using System.Collections.Generic;
using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Singleton lookup for all available ModifierData assets.
    /// </summary>
    public abstract partial class ModifierDatabase<TData> : MonoBehaviour, IModifierDatabase<TData>
        where TData : IModifierData
    {
        #region Serialized Fields

        [SerializeField, Tooltip("All modifier data assets in the project.")]
        private TData[] _allModifiers;
        private Dictionary<ushort, TData> _lookupById;

        #endregion

        #region Lookup

        private void BuildLookup()
        {
            _lookupById = new Dictionary<ushort, TData>(_allModifiers.Length);
            foreach (var modifier in _allModifiers)
            {
                if (!_lookupById.ContainsKey(modifier.Id))
                {
                    _lookupById.Add(modifier.Id, modifier);
                }
            }
        }

        /// <inheritdoc/>
        public IReadOnlyCollection<TData> GetAllData() => _allModifiers;

        /// <inheritdoc/>
        public TData GetModifierData(ushort id)
            => _lookupById != null && _lookupById.TryGetValue(id, out var data)
                ? data
                : default;

        #endregion

        #region UNITY CALLBACKS

        private void Awake()
        {
            var instance = IModifierDatabase<TData>.Instance as ModifierDatabase<TData>;
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }
            else
            {
                ModifierDatabaseIterator.Container.RegisterSingle<IModifierDatabase<TData>, TData>(this);
            }

            BuildLookup();
        }

        #endregion

    }
}
