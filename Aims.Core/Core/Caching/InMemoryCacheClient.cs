namespace Aims.Core
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Tasks;

    public class InMemoryCacheClient : ICacheClient
    {
        private ConcurrentDictionary<string, CacheEntry> _memory;

        private readonly CancellationTokenSource _cacheDisposedCancellationTokenSource;

        private readonly object _lock = new object();

        public InMemoryCacheClient()
        {
            this._memory = new ConcurrentDictionary<string, CacheEntry>();

            this._cacheDisposedCancellationTokenSource = new CancellationTokenSource();
            TaskHelper.RunPeriodic(this.DoMaintenanceWork, TimeSpan.FromMilliseconds(50), this._cacheDisposedCancellationTokenSource.Token);
        }

        public bool FlushOnDispose { get; set; }

        public int Count
        {
            get
            {
                return this._memory.Count;
            }
        }

        public int? MaxItems { get; set; }

        public ICollection<string> Keys
        {
            get
            {
                return this._memory.ToArray().OrderBy(kvp => kvp.Value.LastAccessTicks).ThenBy(kvp => kvp.Value.InstanceNumber).Select(kvp => kvp.Key).ToList();
            }
        }

        private bool CacheAdd(string key, object value)
        {
            return this.CacheAdd(key, value, DateTime.MaxValue);
        }

        private bool TryGetValue(string key, out CacheEntry entry)
        {
            return this._memory.TryGetValue(key, out entry);
        }

        private void Set(string key, CacheEntry entry)
        {
            if (entry.ExpiresAt < System.DateTime.UtcNow)
            {
                this.Remove(key);
                return;
            }

            lock (this._lock) this._memory[key] = entry;

            if (this.MaxItems.HasValue && this._memory.Count > this.MaxItems.Value)
            {
                string oldest = this._memory.ToArray().OrderBy(kvp => kvp.Value.LastAccessTicks).ThenBy(kvp => kvp.Value.InstanceNumber).First().Key;
                CacheEntry cacheEntry;
                this._memory.TryRemove(oldest, out cacheEntry);
            }
        }

        private bool CacheAdd(string key, object value, System.DateTime expiresAt)
        {
            expiresAt = expiresAt.ToUniversalTime();
            if (expiresAt < DateTime.UtcNow)
            {
                this.Remove(key);
                return false;
            }

            lock (this._lock)
            {
                CacheEntry entry;
                if (this.TryGetValue(key, out entry))
                {
                    return false;
                }

                entry = new CacheEntry(value, expiresAt);
                this.Set(key, entry);

                return true;
            }
        }

        private bool CacheSet(string key, object value)
        {
            return this.CacheSet(key, value, DateTime.MaxValue);
        }

        private bool CacheSet(string key, object value, System.DateTime expiresAt)
        {
            return this.CacheSet(key, value, expiresAt, null);
        }

        private bool CacheSet(string key, object value, System.DateTime expiresAt, long? checkLastModified)
        {
            expiresAt = expiresAt.ToUniversalTime();
            if (expiresAt < System.DateTime.UtcNow)
            {
                this.Remove(key);
                return false;
            }

            CacheEntry entry;
            if (!this.TryGetValue(key, out entry))
            {
                entry = new CacheEntry(value, expiresAt);
                this.Set(key, entry);
                return true;
            }

            if (checkLastModified.HasValue && entry.LastModifiedTicks != checkLastModified.Value)
            {
                return false;
            }

            entry.Value = value;
            entry.ExpiresAt = expiresAt;

            return true;
        }

        private bool CacheReplace(string key, object value)
        {
            return this.CacheReplace(key, value, System.DateTime.MaxValue);
        }

        private bool CacheReplace(string key, object value, System.DateTime expiresAt)
        {
            return !this.CacheSet(key, value, expiresAt);
        }

        public void Dispose()
        {
            if (this._cacheDisposedCancellationTokenSource != null)
            {
                this._cacheDisposedCancellationTokenSource.Cancel();
            }

            if (!this.FlushOnDispose)
            {
                return;
            }

            this._memory = new ConcurrentDictionary<string, CacheEntry>();
        }

        public bool Remove(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return true;
            }

            CacheEntry item;
            return this._memory.TryRemove(key, out item);
        }

        public void RemoveAll(IEnumerable<string> keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    this.Remove(key);
                }
                catch (Exception ex)
                {
                    // Message("Error trying to remove {0} from the cache", key)//;
                }
            }
        }

        public object Get(string key)
        {
            long lastModifiedTicks;
            return this.Get(key, out lastModifiedTicks);
        }

        public object Get(string key, out long lastModifiedTicks)
        {
            lastModifiedTicks = 0;

            CacheEntry cacheEntry;
            if (!this._memory.TryGetValue(key, out cacheEntry))
            {
                return null;
            }

            if (cacheEntry.ExpiresAt < System.DateTime.UtcNow)
            {
                this._memory.TryRemove(key, out cacheEntry);
                return null;
            }

            lastModifiedTicks = cacheEntry.LastModifiedTicks;
            return cacheEntry.Value;
        }

        public T Get<T>(string key)
        {
            object value = this.Get(key);
            if (value != null)
            {
                return (T)value;
            }

            return default(T);
        }

        public bool TryGet<T>(string key, out T value)
        {
            value = default(T);
            if (!this._memory.ContainsKey(key))
            {
                return false;
            }

            try
            {
                value = this.Get<T>(key);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private readonly object _lockObject = new object();

        private long UpdateCounter(string key, long value, TimeSpan? expiresIn = null)
        {
            if (expiresIn.HasValue && expiresIn.Value.Ticks < 0)
            {
                this.Remove(key);
                return -1;
            }

            lock (this._lockObject)
            {
                if (!this._memory.ContainsKey(key))
                {
                    if (expiresIn.HasValue)
                    {
                        Set(key, value, expiresIn.Value);
                    }
                    else
                    {
                        Set(key, value);
                    }

                    return value;
                }

                var current = this.Get<long>(key);
                if (expiresIn.HasValue)
                {
                    Set(key, current += value, expiresIn.Value);
                }
                else
                {
                    Set(key, current += value);
                }

                return current;
            }
        }

        public long Increment(string key, uint amount)
        {
            return this.UpdateCounter(key, amount);
        }

        public long Increment(string key, uint amount, System.DateTime expiresAt)
        {
            return this.UpdateCounter(key, amount, expiresAt.ToUniversalTime().Subtract(System.DateTime.UtcNow));
        }

        public long Increment(string key, uint amount, TimeSpan expiresIn)
        {
            return this.UpdateCounter(key, amount, expiresIn);
        }

        public long Decrement(string key, uint amount)
        {
            return this.UpdateCounter(key, amount * -1);
        }

        public long Decrement(string key, uint amount, System.DateTime expiresAt)
        {
            return this.UpdateCounter(key, amount * -1, expiresAt.ToUniversalTime().Subtract(System.DateTime.UtcNow));
        }

        public long Decrement(string key, uint amount, TimeSpan expiresIn)
        {
            return this.UpdateCounter(key, amount * -1, expiresIn);
        }

        public bool Add<T>(string key, T value)
        {
            return this.CacheAdd(key, value);
        }

        public bool Set<T>(string key, T value)
        {
            return this.CacheSet(key, value);
        }

        public bool Replace<T>(string key, T value)
        {
            return this.CacheReplace(key, value);
        }

        public bool Add<T>(string key, T value, System.DateTime expiresAt)
        {
            return this.CacheAdd(key, value, expiresAt);
        }

        public bool Set<T>(string key, T value, System.DateTime expiresAt)
        {
            return this.CacheSet(key, value, expiresAt);
        }

        public bool Replace<T>(string key, T value, System.DateTime expiresAt)
        {
            return this.CacheReplace(key, value, expiresAt);
        }

        public bool Add<T>(string key, T value, TimeSpan expiresIn)
        {
            return this.CacheAdd(key, value, System.DateTime.UtcNow.Add(expiresIn));
        }

        public bool Set<T>(string key, T value, TimeSpan expiresIn)
        {
            return this.CacheSet(key, value, System.DateTime.UtcNow.Add(expiresIn));
        }

        public bool Replace<T>(string key, T value, TimeSpan expiresIn)
        {
            return this.CacheReplace(key, value, System.DateTime.UtcNow.Add(expiresIn));
        }

        public void FlushAll()
        {
            this._memory.Clear();
        }

        public IDictionary<string, T> GetAll<T>(IEnumerable<string> keys)
        {
            var valueMap = new Dictionary<string, T>();
            foreach (string key in keys)
            {
                var value = this.Get<T>(key);
                valueMap[key] = value;
            }

            return valueMap;
        }

        public void SetAll<T>(IDictionary<string, T> values)
        {
            if (values == null)
            {
                return;
            }

            foreach (var entry in values)
            {
                this.Set(entry.Key, entry.Value);
            }
        }

        public DateTime? GetExpiration(string key)
        {
            CacheEntry value;
            if (!this._memory.TryGetValue(key, out value))
            {
                return null;
            }

            if (value.ExpiresAt >= System.DateTime.UtcNow)
            {
                return value.ExpiresAt;
            }

            this._memory.TryRemove(key, out value);
            return null;
        }

        public void SetExpiration(string key, System.DateTime expiresAt)
        {
            expiresAt = expiresAt.ToUniversalTime();
            if (expiresAt < System.DateTime.UtcNow)
            {
                this.Remove(key);
                return;
            }

            CacheEntry value;
            if (this._memory.TryGetValue(key, out value))
            {
                value.ExpiresAt = expiresAt;
            }
        }

        public void SetExpiration(string key, TimeSpan expiresIn)
        {
            this.SetExpiration(key, System.DateTime.UtcNow.Add(expiresIn));
        }

        public void RemoveByPattern(string pattern)
        {
            this.RemoveByRegex(pattern.Replace("*", ".*").Replace("?", ".+"));
        }

        public void RemoveByRegex(string pattern)
        {
            var regex = new Regex(pattern);
            IEnumerator<KeyValuePair<string, CacheEntry>> enumerator = this._memory.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    KeyValuePair<string, CacheEntry> current = enumerator.Current;
                    if (regex.IsMatch(current.Key) || current.Value.ExpiresAt < System.DateTime.UtcNow)
                    {
                        this.Remove(current.Key);
                    }
                }
            }
            catch (Exception ex)
            {
                // Message("Error trying to remove items from cache with this {0} pattern", pattern)//;
            }
        }

        private Task DoMaintenanceWork()
        {
            IEnumerator<KeyValuePair<string, CacheEntry>> enumerator = this._memory.GetEnumerator();
            try
            {
                System.DateTime now = System.DateTime.UtcNow;
                while (enumerator.MoveNext())
                {
                    KeyValuePair<string, CacheEntry> current = enumerator.Current;
                    if (current.Value.ExpiresAt < now)
                    {
                        this.Remove(current.Key);
                        this.OnItemExpired(current.Key);

                        // Message("Removing expired key: key={0} expiresat={1} now={2}", current.Key, current.Value.ExpiresAt, now);
                    }
                }
            }
            catch (Exception ex)
            {
                // Message("Error trying to remove expired items from cache.")//;
            }

            return TaskHelper.Completed();
        }

        public event EventHandler<string> ItemExpired;

        protected void OnItemExpired(string key)
        {
            if (this.ItemExpired == null)
            {
                return;
            }

            this.ItemExpired(this, key);
        }

        private class CacheEntry
        {
            private object _cacheValue;

            private static long _instanceCount = 0;

#if DEBUG
            private long _usageCount = 0;
#endif

            public CacheEntry(object value, System.DateTime expiresAt)
            {
                this.Value = value;
                this.ExpiresAt = expiresAt;
                this.LastModifiedTicks = System.DateTime.UtcNow.Ticks;
                this.InstanceNumber = Interlocked.Increment(ref _instanceCount);
            }

            internal long InstanceNumber { get; private set; }

            internal System.DateTime ExpiresAt { get; set; }

            internal long LastAccessTicks { get; private set; }

            internal long LastModifiedTicks { get; private set; }

#if DEBUG

            internal long UsageCount
            {
                get
                {
                    return this._usageCount;
                }
            }

#endif

            internal object Value
            {
                get
                {
                    this.LastAccessTicks = System.DateTime.UtcNow.Ticks;
#if DEBUG
                    Interlocked.Increment(ref this._usageCount);
#endif
                    return this._cacheValue;
                }

                set
                {
                    this._cacheValue = value;
                    this.LastAccessTicks = System.DateTime.UtcNow.Ticks;
                    this.LastModifiedTicks = System.DateTime.UtcNow.Ticks;
                }
            }
        }
    }
}