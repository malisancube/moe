namespace Aims.Core
{
    #region References

    using System;

    #endregion

    public class ActivatorServiceProvider : IServiceProvider
    {
        public object GetService(Type serviceType)
        {
            if (serviceType == null || serviceType.IsInterface || serviceType.IsAbstract)
            {
                return null;
            }

            try
            {
                return Activator.CreateInstance(serviceType);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}