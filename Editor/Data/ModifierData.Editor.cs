using UnityEngine;

namespace Gamenator.Modifiers.Data
{
    public abstract partial class ModifierData<TSubgroup> : ScriptableObject, IModifierData
        where TSubgroup : System.Enum
    {
#if UNITY_EDITOR
        private void Validate()
        {
            // Find all ModifierData assets in the project
            var guids = UnityEditor.AssetDatabase.FindAssets("t:ModifierData");
            bool duplicate = false;

            foreach (var guid in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var other = UnityEditor.AssetDatabase.LoadAssetAtPath<ModifierData<TSubgroup>>(path);
                if (other == null || other == this)
                    continue;

                // If another asset has our ID, mark as duplicate
                if (other.Id == Id)
                {
                    duplicate = true;
                    break;
                }
            }

            // If uninitialized or we found a duplicate, assign a fresh ID
            if (Id == 0 || duplicate)
            {
                ushort newId;
                do
                {
                    newId = (ushort)Random.Range(1, ushort.MaxValue);
                }
                // Ensure newId is not already in use
                while (System.Array.Exists(guids, guid =>
                {
                    var other = UnityEditor.AssetDatabase.LoadAssetAtPath<ModifierData<TSubgroup>>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
                    return other != null && other != this && other.Id == newId;
                }));

                Id = newId;
                UnityEditor.EditorUtility.SetDirty(this);
                Debug.Log($"ModifierData.OnValidate() assigned new unique ID {Id} to asset {name}");
            }
        }
        
        private void OnValidate()
        {
            Validate();
        }
#endif
    }
}
