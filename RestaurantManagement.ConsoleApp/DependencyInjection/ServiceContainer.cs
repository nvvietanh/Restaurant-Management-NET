using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxManagement.DependencyInjection
{
    /// <summary>
    /// Simple manual dependency container
    /// </summary>
    public class ServiceContainer : IDisposable
    {
        // Dictionary to hold singleton instances which are created once and reused over the lifetime of the application.
        // (efficient for stateless services, prevent resource leaks or unnecessary recreation).
        private readonly Dictionary<Type, object> _singletons = new();

        /* Dictionary to hold transient factories.
         * Func<object> is a delegate that creates a new instance each time it's called.
         */
        private readonly Dictionary<Type, Func<object>> _transients = new();

        /// <summary>
        /// Circular Dependency Detection Stack
        /// Purpose: Detect circular dependencies during service resolution
        /// </summary>
        /// <remarks>
        /// Example of Circular Dependency: ServiceA -> ServiceB -> ServiceC -> ServiceA
        /// About thread safety: Using HashSet is not thread-safe and should only be used in single-threaded scenarios.
        /// </remarks>
        private readonly HashSet<Type> _resolutionStack = new();

        // Flag to track if the container has been disposed
        // This is used to prevent multiple disposals and ensure resources are cleaned up properly
        private bool _disposed = false;

        /// <summary>
        /// Registers a singleton instance of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the service.</typeparam>
        /// <param name="instance">The instance to register.</param>
        public void RegisterSingleton<T>(T instance)
        {
            _singletons[typeof(T)] = instance ?? throw new ArgumentNullException(nameof(instance));
        }

        /// <summary>
        /// Registers a singleton factory that creates an instance of the specified type.
        /// </summary> 
        /// <typeparam name="T">The type of the service.</typeparam>
        /// <param name="factory">Factory method to create the instance.</param>
        public void RegisterSingleton<T>(Func<T> factory)
        {
            _singletons[typeof(T)] = new Lazy<T>(factory);
        }

        /// <summary>
        /// Registers a transient service that creates a new instance each time it is requested.
        /// </summary>
        /// <typeparam name="T">The type of the service.</typeparam>
        /// <param name="factory">Factory method to create the instance.</param>
        public void RegisterTransient<T>(Func<T> factory)
        {
            _transients[typeof(T)] = () => factory();
        }

        /// <summary>
        /// Resolves a service of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the service to resolve.</typeparam>
        /// <returns>The resolved service instance.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when:
        /// 1. Service is not registered
        /// 2. Circular dependency is detected
        /// </exception>
        /// <exception cref="ObjectDisposedException">Thrown when container is disposed</exception>
        public T Resolve<T>()
        {
            ThrowIfDisposed();
            return (T)ResolveInternal(typeof(T));
        }

        /// <summary>
        /// Internal method to resolve service with Circular Dependency Detection
        /// </summary>
        /// <remarks>
        /// Mechanism:
        /// - When resolving a service, add its type to the stack
        /// - If the type is already in the stack, it indicates a circular dependency
        /// - After resolution, remove all types from the stack
        /// </remarks>
        /// <param name="type">Type of the service that need to resolve</param>
        /// <returns>Instance of the service</returns>
        /// <exception cref="InvalidOperationException">Thrown when circular dependency is detected or service is not registered</exception>
        private object ResolveInternal(Type type)
        {
            // Step 1: Circular Dependency Checking
            // If the type is already in the resolution stack, it means a circular dependency
            if (_resolutionStack.Contains(type))
            {
                // Create a detailed error message about the dependency chain
                var dependencyChain = string.Join(" -> ", _resolutionStack.Select(t => t.Name));
                var circularReference = $"{dependencyChain} -> {type.Name}";
                
                throw new InvalidOperationException(
                    $"Circular dependency detected: {circularReference}. " +
                    $"Service '{type.Name}' depends on itself through a chain of dependencies.");
            }

            // Step 2: Add type to resolution stack
            // Mark this type as being resolved
            _resolutionStack.Add(type);

            try
            {
                // Step 3: Resolve the service
                
                // Check singletons
                if (_singletons.TryGetValue(type, out var singleton))
                {
                    // Handle different Lazy<T> types
                    if (singleton.GetType().IsGenericType && 
                        singleton.GetType().GetGenericTypeDefinition() == typeof(Lazy<>))
                    {
                        // Get the Value property from Lazy<T>
                        var valueProperty = singleton.GetType().GetProperty("Value");
                        return valueProperty.GetValue(singleton);
                    }
                    // If it's a direct instance, return it
                    return singleton;
                }

                // Check transients
                if (_transients.TryGetValue(type, out var transientFactory))
                {
                    // invoke the factory to create a new instance
                    return transientFactory();
                }

                // Service not found
                throw new InvalidOperationException($"Service of type {type.Name} is not registered");
            }
            finally
            {
                // Step 4: Remove type from resolution stack 
                // (whether successful or failed) to avoid affecting future resolutions
                _resolutionStack.Remove(type);
            }
        }

        // Check if service is registered
        public bool IsRegistered<T>()
        {
            ThrowIfDisposed();
            var type = typeof(T);
            return _singletons.ContainsKey(type) || _transients.ContainsKey(type);
        }

        /// <summary>
        /// Get all registered service types.
        /// </summary>
        /// <returns>All registered service types</returns>
        public IEnumerable<Type> GetRegisteredTypes()
        {
            ThrowIfDisposed();
            return _singletons.Keys.Union(_transients.Keys);
        }

        /// <summary>
        /// Checks if the container has been disposed
        /// </summary>
        public bool IsDisposed => _disposed;

        /// <summary>
        /// Throws ObjectDisposedException if container is disposed
        /// </summary>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ServiceContainer));
            }
        }

        /// <summary>
        /// Disposes the service container and releases resources.
        /// </summary>
        public void Dispose()
        {
            if (_disposed) return;

            try
            {
                // Dispose only singletons which should be the most critical resources like DB connections
                DisposeSingletons();
            }
            catch (Exception ex)
            {
                // Log disposal errors
                System.Console.WriteLine($"Error during disposal: {ex.Message}");
            }
            finally
            {
                // Always cleanup collections
                CleanupCollections();
                _disposed = true;
            }
        }

        /// <summary>
        /// Disposes all singleton services that implement IDisposable
        /// </summary>
        private void DisposeSingletons()
        {
            foreach (var singleton in _singletons.Values)
            {
                try
                {
                    if (singleton is IDisposable directDisposable)
                    {
                        directDisposable.Dispose();
                    }
                    else if (IsLazyType(singleton) && IsLazyValueCreated(singleton))
                    {
                        var value = GetLazyValue(singleton);
                        if (value is IDisposable lazyDisposable)
                        {
                            lazyDisposable.Dispose();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log individual errors but continue disposing other services
                    System.Diagnostics.Debug.WriteLine(
                        $"Error disposing {singleton?.GetType().Name}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Checks if an object is a Lazy<T> type
        /// </summary>
        private static bool IsLazyType(object obj)
        {
            return obj.GetType().IsGenericType && 
                   obj.GetType().GetGenericTypeDefinition() == typeof(Lazy<>);
        }

        /// <summary>
        /// Checks if a Lazy<T> value has been created
        /// </summary>
        private static bool IsLazyValueCreated(object lazy)
        {
            var property = lazy.GetType().GetProperty("IsValueCreated");
            return property != null && (bool)property.GetValue(lazy);
        }

        /// <summary>
        /// Gets the value from a Lazy<T> object
        /// </summary>
        private static object GetLazyValue(object lazy)
        {
            var property = lazy.GetType().GetProperty("Value");
            return property?.GetValue(lazy);
        }

        /// <summary>
        /// Cleans up all internal collections
        /// </summary>
        private void CleanupCollections()
        {
            _singletons.Clear();
            _transients.Clear();
            _resolutionStack.Clear();
        }
    }
}
