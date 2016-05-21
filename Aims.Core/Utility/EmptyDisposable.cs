namespace Aims.Utility
{
    #region References

    using System;

    #endregion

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