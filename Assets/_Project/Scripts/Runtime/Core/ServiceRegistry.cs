using System;
using System.Collections.Generic;

namespace PredictBattleField.Core
{
    public sealed class ServiceRegistry
    {
        private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public void Register<TService>(TService service) where TService : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            services[typeof(TService)] = service;
        }

        public TService Resolve<TService>() where TService : class
        {
            object service;
            if (services.TryGetValue(typeof(TService), out service))
            {
                return (TService)service;
            }

            throw new InvalidOperationException("Service is not registered: " + typeof(TService).FullName);
        }

        public bool TryResolve<TService>(out TService service) where TService : class
        {
            object value;
            if (services.TryGetValue(typeof(TService), out value))
            {
                service = (TService)value;
                return true;
            }

            service = null;
            return false;
        }
    }
}

