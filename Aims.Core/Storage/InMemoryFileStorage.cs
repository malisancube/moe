
namespace Aims.Storage
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Tasks;

    public class InMemoryFileStorage : IFileStorage
    {
        private readonly Dictionary<string, Tuple<FileSpec, byte[]>> _storage = new Dictionary<string, Tuple<FileSpec, byte[]>>(StringComparer.OrdinalIgnoreCase);

        private readonly object _lock = new object();

        public InMemoryFileStorage()
            : this(1024 * 1024 * 256, 100)
        {
        }

        public InMemoryFileStorage(long maxFileSize, int maxFiles)
        {
            this.MaxFileSize = maxFileSize;
            this.MaxFiles = maxFiles;
        }

        public long MaxFileSize { get; set; }

        public long MaxFiles { get; set; }

        public Task<Stream> GetFileStreamAsync(string path, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            lock (this._lock)
            {
                if (!this._storage.ContainsKey(path))
                {
                    return Task.FromResult<Stream>(null);
                }

                return Task.FromResult<Stream>(new MemoryStream(this._storage[path].Item2));
            }
        }

        public async Task<FileSpec> GetFileInfoAsync(string path)
        {
            return await this.ExistsAsync(path) ? this._storage[path].Item1 : null;
        }

        public Task<bool> ExistsAsync(string path)
        {
            return Task.FromResult(this._storage.ContainsKey(path));
        }

        private static byte[] ReadBytes(Stream input)
        {
            using (var ms = new MemoryStream())
            {
                input.CopyTo(ms);
                return ms.ToArray();
            }
        }

        public Task<bool> SaveFileAsync(string path, Stream stream, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            byte[] contents = ReadBytes(stream);
            if (contents.Length > this.MaxFileSize)
            {
                // Todo: Convert to MBs
                throw new ArgumentException(string.Format("File size {0} exceeds the maximum size of {1}.", contents.Length, this.MaxFileSize));
            }

            lock (this._lock)
            {
                this._storage[path] = Tuple.Create(new FileSpec { Created = DateTime.Now, Modified = DateTime.Now, Path = path, Size = contents.Length }, contents);

                if (this._storage.Count > this.MaxFiles)
                {
                    this._storage.Remove(this._storage.OrderByDescending(kvp => kvp.Value.Item1.Created).First().Key);
                }
            }

            return Task.FromResult(true);
        }

        public Task<bool> RenameFileAsync(string path, string newpath, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            if (string.IsNullOrWhiteSpace(newpath))
            {
                throw new ArgumentNullException("newpath");
            }

            lock (this._lock)
            {
                if (!this._storage.ContainsKey(path))
                {
                    return Task.FromResult(false);
                }

                this._storage[newpath] = this._storage[path];
                this._storage[newpath].Item1.Path = newpath;
                this._storage[newpath].Item1.Modified = DateTime.Now;
                this._storage.Remove(path);
            }

            return Task.FromResult(true);
        }

        public Task<bool> CopyFileAsync(string path, string targetpath, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            if (string.IsNullOrWhiteSpace(targetpath))
            {
                throw new ArgumentNullException("targetpath");
            }

            lock (this._lock)
            {
                if (!this._storage.ContainsKey(path))
                {
                    return Task.FromResult(false);
                }

                this._storage[targetpath] = this._storage[path];
                this._storage[targetpath].Item1.Path = targetpath;
                this._storage[targetpath].Item1.Modified = DateTime.Now;
            }

            return Task.FromResult(true);
        }

        public Task<bool> DeleteFileAsync(string path, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            lock (this._lock)
            {
                if (!this._storage.ContainsKey(path))
                {
                    return Task.FromResult(false);
                }

                this._storage.Remove(path);
            }

            return Task.FromResult(true);
        }

        public async Task<IEnumerable<FileSpec>> GetFileListAsync(string searchPattern = null, int? limit = null, int? skip = null, CancellationToken cancellationToken = new CancellationToken())
        {
            if (limit.HasValue && limit.Value <= 0)
            {
                return new List<FileSpec>();
            }

            if (searchPattern == null)
            {
                searchPattern = "*";
            }

            var regex = new Regex("^" + Regex.Escape(searchPattern).Replace("\\*", ".*?") + "$");
            lock (this._lock) return this._storage.Keys.Where(k => regex.IsMatch(k)).Select(k => this._storage[k].Item1).Skip(skip ?? 0).Take(limit ?? int.MaxValue).ToList();
        }

        public void Dispose()
        {
            if (this._storage != null)
            {
                this._storage.Clear();
            }
        }
    }
}