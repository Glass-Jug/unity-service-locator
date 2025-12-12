using System;
using System.Collections.Generic;

namespace GlassJug.ServiceLocator
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new();

        /// <summary>
        /// Registers service. Services can be retrieved with <see cref="RegisterService"/> 
        /// </summary>
        /// <param name="service">The service object to register.</param>
        /// <param name="collisionBehavior">The behavior to use when a service of the same type is already registered.</param>
        /// <typeparam name="T">Type of the registered service. This is used to identify the service.</typeparam>
        public static void RegisterService<T>(T service, CollisionBehavior collisionBehavior = CollisionBehavior.Ignore)
        {
            if (!Services.ContainsKey(typeof(T)))
                Services.Add(typeof(T), service);
            else
                switch (collisionBehavior)
                {
                    case CollisionBehavior.Ignore:
                        return;
                    case CollisionBehavior.Replace:
                        Services[typeof(T)] = service;
                        break;
                    case CollisionBehavior.Exception:
                        throw new ArgumentException($"Attempted register of service of type: {nameof(T)} which has been registered already.");
                    default:
                        throw new ArgumentOutOfRangeException(nameof(collisionBehavior), collisionBehavior, null);
                }
        }

        public static T GetService<T>()
        {
            if (!Services.ContainsKey(typeof(T)))
                throw new ArgumentException($"Attempted get service of type: {nameof(T)} which was never registered.");
            
            return (T)Services[typeof(T)];
        }

        public static bool TryGetService<T>(out T service)
        {
            if (!Services.ContainsKey(typeof(T)))
            {
                service = default;
                return false;
            }
            
            service = (T)Services[typeof(T)];
            return true;
        }

        public static void UnregisterService<T>()
        {
            if (Services.ContainsKey(typeof(T)))
                Services.Remove(typeof(T));
        }

        public static void UnregisterAllServices()
        {
            Services.Clear();
        }
    }
}