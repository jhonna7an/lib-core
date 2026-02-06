using System.Reflection;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    public static class ExceptionFactory
    {
        private static Dictionary<int, Type>? _statusCodeMappings;
        private static readonly object _lock = new();

        private static Dictionary<int, Type> GetMappings()
        {
            if (_statusCodeMappings is not null)
                return _statusCodeMappings;

            lock (_lock)
            {
                _statusCodeMappings ??= BuildMappings();
            }

            return _statusCodeMappings;
        }

        private static Dictionary<int, Type> BuildMappings()
        {
            var mappings = new Dictionary<int, Type>();

            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !a.FullName!.StartsWith("System") && !a.FullName.StartsWith("Microsoft"));

            foreach (var assembly in assemblies)
            {
                try
                {
                    var exceptionTypes = assembly.GetTypes()
                        .Where(t => typeof(IBaseException).IsAssignableFrom(t)
                                 && !t.IsInterface
                                 && !t.IsAbstract);

                    foreach (var type in exceptionTypes)
                    {
                        var attribute = type.GetCustomAttribute<HttpStatusCodeMappingAttribute>();
                        if (attribute is not null)
                        {
                            var statusCode = (int)attribute.StatusCode;
                            mappings.TryAdd(statusCode, type);
                        }
                    }
                }
                catch (ReflectionTypeLoadException)
                {
                    // Ignorar assemblies que no se pueden cargar
                }
            }

            return mappings;
        }

        /// <summary>
        /// Fuerza el re-escaneo de assemblies. Útil si se cargan assemblies dinámicamente.
        /// </summary>
        public static void Refresh()
        {
            lock (_lock)
            {
                _statusCodeMappings = null;
            }
        }

        public static IBaseException Create(
            int statusCode,
            string message,
            List<ErrorPropagationDetailViewModel> errors,
            ExceptionStack exceptionStack)
        {
            if (!GetMappings().TryGetValue(statusCode, out var exceptionType))
            {
                return PropagatedHttpException.Instance(message, statusCode, exceptionStack);
            }

            if (typeof(IBaseWithErrorDetailsException).IsAssignableFrom(exceptionType))
            {
                return CreateWithDetails(exceptionType, errors, exceptionStack);
            }

            return CreateWithMessage(exceptionType, message, exceptionStack);
        }

        private static IBaseException CreateWithMessage(Type type, string message, ExceptionStack exceptionStack)
        {
            var method = type.GetMethod("Instance", [typeof(string), typeof(ExceptionStack)]);

            if (method is null)
                return UnhandledProcessException.Instance(message, exceptionStack);

            return (IBaseException)method.Invoke(null, [message, exceptionStack])!;
        }

        private static IBaseException CreateWithDetails(
            Type type,
            List<ErrorPropagationDetailViewModel> errors,
            ExceptionStack exceptionStack)
        {
            var method = type.GetMethod("Instance",
                [typeof(List<ErrorPropagationDetailViewModel>), typeof(ExceptionStack)]);

            if (method is null)
                return UnhandledProcessException.Instance("Error creating exception with details", exceptionStack);

            return (IBaseException)method.Invoke(null, [errors, exceptionStack])!;
        }
    }
}
