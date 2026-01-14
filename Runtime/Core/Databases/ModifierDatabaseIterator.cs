using Gamenator.Modifiers.Data;
using UnityEngine;

namespace Gamenator.Modifiers.Controllers
{
    /// <summary>
    /// Provides a singleton iterator and registry for modifier database implementations.
    /// Allows registering and retrieving a single IModifierDatabase instance per data type.
    /// </summary>
    public class ModifierDatabaseIterator
    {
        private static ModifierDatabaseIterator _instance;

        /// <summary>
        /// Gets the singleton instance of the ModifierDatabaseIterator.
        /// </summary>
        public static ModifierDatabaseIterator Container
            => _instance ??= new ModifierDatabaseIterator();

        /// <summary>
        /// Registers a single implementation for a specific modifier database type.
        /// </summary>
        /// <typeparam name="TDatabase">The database implementation type, must implement IModifierDatabase&lt;TData&gt;.</typeparam>
        /// <typeparam name="TData">The modifier data type, must implement IModifierData.</typeparam>
        /// <param name="implementation">The database instance to register.</param>
        /// <returns>The registered database instance.</returns>
        public TDatabase RegisterSingle<TDatabase, TData>(TDatabase implementation)
            where TDatabase : IModifierDatabase<TData>
            where TData : IModifierData
            => Implementation<TDatabase, TData>.ServiceInstance = implementation;

        /// <summary>
        /// Retrieves the registered database instance for a specific data type.
        /// </summary>
        /// <typeparam name="TDatabase">The database implementation type.</typeparam>
        /// <typeparam name="TData">The modifier data type.</typeparam>
        /// <returns>The registered database instance.</returns>
        public TDatabase Single<TDatabase, TData>()
            where TDatabase : IModifierDatabase<TData>
            where TData : IModifierData
            => Implementation<TDatabase, TData>.ServiceInstance;

        /// <summary>
        /// Internal static class to hold the service instance for each database type.
        /// </summary>
        /// <typeparam name="TDatabase">The database implementation type.</typeparam>
        /// <typeparam name="TData">The modifier data type.</typeparam>
        private static class Implementation<TDatabase, TData>
            where TDatabase : IModifierDatabase<TData>
            where TData : IModifierData
        {
            /// <summary>
            /// The registered service instance for the specified database type.
            /// </summary>
            public static TDatabase ServiceInstance;
        }

        /// <summary>
        /// Resets the singleton instance when the runtime domain is initialized.
        /// Executed only in the Unity editor to clear the instance between play sessions.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
#if UNITY_EDITOR
            _instance = null;
#endif
        }
    }
}
