using System.Collections.Generic;
using Gamenator.Modifiers.Data;

namespace Gamenator.Modifiers.Controllers
{
    public interface IModifierDatabase<out TData>
        where TData : IModifierData
    {
        public static IModifierDatabase<TData> Instance => ModifierDatabaseIterator.Container.Single<IModifierDatabase<TData>, TData>();

        /// <summary>
        /// Retrieves a ModifierData by its ID, or null if not found.
        /// </summary>
        public TData GetModifierData(ushort id);
        
        /// <summary>
        /// Return all data.
        /// </summary>
        public IReadOnlyCollection<TData> GetAllData();
    }
}
