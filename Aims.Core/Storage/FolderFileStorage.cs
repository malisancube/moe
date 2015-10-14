
namespace Aims.Storage
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Aims.Utility;

    public class FolderFileStorage : IFileStorage
    {
        private readonly object _lockObject = new object();

        public FolderFileStorage(string folder)
        {
            folder = PathHelper.ExpandPath(folder);

            if (!Path.IsPathRooted(folder))
            {
                folder = Path.GetFullPath(folder);
            }

            if (!folder.EndsWith("\\"))
            {
                folder += "\\";
            }

            this.Folder = folder;

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        public string Folder { get; set; }

        public async Task<Stream> GetFileStreamAsync(string path, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            try
            {
                if (!await this.ExistsAsync(path))
                {
                    return null;
                }

                return File.OpenRead(Path.Combine(this.Folder, path));
            }
            catch (FileNotFoundException)
            {
                return null;
            }
        }

        public async Task<FileSpec> GetFileInfoAsync(string path)
        {
            var info = new FileInfo(path);
            if (!info.Exists)
            {
                return null;
            }

            return new FileSpec { Path = path.Replace(this.Folder, string.Empty), Created = info.CreationTime, Modified = info.LastWriteTime, Size = info.Length };
        }

        public async Task<bool> ExistsAsync(string path)
        {
            return File.Exists(Path.Combine(this.Folder, path));
        }

        public async Task<bool> SaveFileAsync(string path, Stream stream, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            string directory = Path.GetDirectoryName(Path.Combine(this.Folder, path));
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            try
            {
                using (FileStream fileStream = File.Create(Path.Combine(this.Folder, path)))
                {
                    if (stream.CanSeek)
                    {
                        stream.Seek(0, SeekOrigin.Begin);
                    }

                    stream.CopyTo(fileStream);
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> RenameFileAsync(string path, string newpath, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            if (string.IsNullOrWhiteSpace(newpath))
            {
                throw new ArgumentNullException("newpath");
            }

            try
            {
                lock (this._lockObject)
                {
                    string directory = Path.GetDirectoryName(newpath);
                    if (directory != null && !Directory.Exists(Path.Combine(this.Folder, directory)))
                    {
                        Directory.CreateDirectory(Path.Combine(this.Folder, directory));
                    }

                    File.Move(Path.Combine(this.Folder, path), Path.Combine(this.Folder, newpath));
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> CopyFileAsync(string path, string targetpath, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            if (string.IsNullOrWhiteSpace(targetpath))
            {
                throw new ArgumentNullException("targetpath");
            }

            try
            {
                lock (this._lockObject)
                {
                    string directory = Path.GetDirectoryName(targetpath);
                    if (directory != null && !Directory.Exists(Path.Combine(this.Folder, directory)))
                    {
                        Directory.CreateDirectory(Path.Combine(this.Folder, directory));
                    }

                    File.Copy(Path.Combine(this.Folder, path), Path.Combine(this.Folder, targetpath));
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> DeleteFileAsync(string path, CancellationToken cancellationToken = new CancellationToken())
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentNullException("path");
            }

            try
            {
                File.Delete(Path.Combine(this.Folder, path));
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public async Task<IEnumerable<FileSpec>> GetFileListAsync(string searchPattern = null, int? limit = null, int? skip = null, CancellationToken cancellationToken = new CancellationToken())
        {
            if (limit.HasValue && limit.Value <= 0)
            {
                return new List<FileSpec>();
            }

            if (string.IsNullOrEmpty(searchPattern))
            {
                searchPattern = "*";
            }

            var list = new List<FileSpec>();
            if (!Directory.Exists(Path.GetDirectoryName(Path.Combine(this.Folder, searchPattern))))
            {
                return list;
            }

            foreach (string path in Directory.GetFiles(this.Folder, searchPattern, SearchOption.AllDirectories).Skip(skip ?? 0).Take(limit ?? int.MaxValue))
            {
                var info = new FileInfo(path);
                if (!info.Exists)
                {
                    continue;
                }

                list.Add(new FileSpec { Path = path.Replace(this.Folder, string.Empty), Created = info.CreationTime, Modified = info.LastWriteTime, Size = info.Length });
            }

            return list;
        }

        public void Dispose()
        {
        }
    }
}