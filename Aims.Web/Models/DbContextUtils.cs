using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public static class DbContextUtils<TContext> where TContext : DbContext
    {
        static object _initializeLock = new object();
        static bool _initializeLoaded = false;

        public static void Setinitializer(IDatabaseInitializer<TContext> initializer = null)
        {
            if (_initializeLoaded)
                return;
            lock (_initializeLock)
            {
                _initializeLoaded = true;
                Database.SetInitializer<TContext>(initializer);
            }
        }
    }
}