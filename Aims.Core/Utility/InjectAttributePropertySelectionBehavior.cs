using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using SimpleInjector;
using SimpleInjector.Advanced;

namespace Aims.Utility
{
    public class InjectAttributePropertySelectionBehavior : IPropertySelectionBehavior
    {
        public bool SelectProperty(Type serviceType, PropertyInfo property)
        {
            return property.GetCustomAttributes(typeof (InjectAttribute), true).Any();
        }
    }

    public class SimpleInjectorCoreDependencyResolver : IDependencyResolver
    {
        private readonly Container _container;

        public SimpleInjectorCoreDependencyResolver(Container container)
        {
            _container = container;
        }

        public object GetService(Type serviceType)
        {
            return _container.GetInstance(serviceType);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _container.GetAllInstances(serviceType);
        }
    }
}