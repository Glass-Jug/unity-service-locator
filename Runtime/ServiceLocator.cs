using System;
using System.Collections.Generic;

namespace GlassJug.ServiceLocator
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new();

        /// <summary>
        /// Registers service. Services can be retrieved with <see cref="GetService"/> 
        /// </summary>
        /// <param name="service">The service object to register.</param>
        /// <param name="collisionBehavior">The behavior to use when a service of the same type is already registered.</param>
        /// <exception cref="ArgumentException">Thrown if collisionBehavior is set to <see cref="CollisionBehavior.Exception"/> and another service of the same type is already registered.</exception>
        /// <typeparam name="T">Type of the registered service. This is used to identify the service.</typeparam>
        /// <seealso cref="CollisionBehavior"/>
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

        /// <summary>
        /// Returns a registered service of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the service. Can be an interface, but a service must be registered as that interface.</typeparam>
        /// <exception cref="ArgumentException">Thrown when the attempted type was not registered.</exception>
        public static T GetService<T>()
        {
            if (!Services.ContainsKey(typeof(T)))
                throw new ArgumentException($"Attempted get service of type: {nameof(T)} which was never registered.");
            
            return (T)Services[typeof(T)];
        }

        /// <summary>
        /// Tries to get registered service and passes it out as <c>service</c>
        /// </summary>
        /// <param name="service">The retrieved service. <c>default(T)</c> if not found</param>
        /// <typeparam name="T">The type of the service. See <see cref="GetService"/></typeparam>
        /// <returns>True if service could have been retrieved, false if not.</returns>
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

        /// <summary>
        /// Unregisters service of the specified type. Do not use this unless you know what you're doing.
        /// It is recommended to only run this in the class of the service you're trying to unregister.
        /// </summary>
        /// <typeparam name="T">The type of the service to unregister</typeparam>
        public static void UnregisterService<T>()
        {
            if (Services.ContainsKey(typeof(T)))
                Services.Remove(typeof(T));
        }

        /// <summary>
        /// Unregisters ALL previously registered services. This should <b>never</b> be used in production.
        /// </summary>
        public static void UnregisterAllServices()
        {
            Services.Clear();
        }
    }
}