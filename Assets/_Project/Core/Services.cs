using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gene.Core
{
    /// <summary>The one global registry. Global services are registered here from the Boot scene.</summary>
    public static class Services
    {
        private static readonly Dictionary<Type, object> Registry = new();

        public static void Register<T>(T service) where T : class => Registry[typeof(T)] = service;

        public static T Get<T>() where T : class
        {
            if (Registry.TryGetValue(typeof(T), out var service)) return (T)service;
            throw new InvalidOperationException(
                $"Service {typeof(T).Name} is not registered. Register it in the Boot scene first.");
        }

        // Domain reload is disabled (Enter Play Mode Options), so statics must be reset on each Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear() => Registry.Clear();
    }
}
