namespace Aims.Core
{
    using System;

    public interface IBootstrappedServiceProvider : IServiceProvider
    {
        IServiceProvider Bootstrap();
    }
}