
namespace Aims.Utility
{
    using System;

    public class EmptyDisposable : IDisposable
    {
        public void Dispose()
        {
        }
    }

    public static class Disposable
    {
        public static IDisposable Empty = new EmptyDisposable();
    }
}