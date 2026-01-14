using System.Collections.Generic;
using System.Linq;
using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Controllers
{
    /// <inheritdoc />
    public abstract partial class ModifierDatabase<TData> : MonoBehaviour, IModifierDatabase<TData>
        where TData : IModifierData
    {
#if UNITY_EDITOR
        private void OnValidate()
        {
            ValidateIds();
        }

        /// <summary>
        /// Check for duplicate IDs
        /// </summary>
        private void ValidateIds()
        {
            if (_allModifiers == null) return;

            // Check for duplicate IDs
            var idSet = new HashSet<TData>();
            foreach (var modifier in _allModifiers)
            {
                if (modifier == null) continue;
                if (!idSet.Add(modifier)) continue;
            }

            _allModifiers = idSet.ToArray();
        }
#endif
    }
}
