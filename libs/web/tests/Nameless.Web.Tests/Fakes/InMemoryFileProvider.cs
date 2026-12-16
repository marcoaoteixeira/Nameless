using System.Collections;
using System.Text;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace Nameless.Web.Fakes;

/// <summary>
///     An in-memory <see cref="IFileProvider"/> whose change token can be
///     fired by the test. Every <see cref="Watch"/> call after a fire returns
///     a fresh token, like the real providers.
/// </summary>
internal sealed class InMemoryFileProvider : IFileProvider {
    private readonly Dictionary<string, Func<Stream>> _files = new(StringComparer.Ordinal);
    private readonly HashSet<string> _directories = new(StringComparer.Ordinal);
    private CancellationTokenSource _changes = new();

    public bool SupportsWatch { get; set; } = true;

    public Exception? DirectoryException { get; set; }

    public int WatchCount { get; private set; }

    public int DirectoryReadCount { get; private set; }

    public InMemoryFileProvider WithDirectory(string path) {
        _directories.Add(path);

        return this;
    }

    public InMemoryFileProvider WithFile(string path, string content) {
        return WithBytes(path, Encoding.UTF8.GetBytes(content));
    }

    public InMemoryFileProvider WithBytes(string path, byte[] content) {
        _files[path] = () => new MemoryStream(content);

        return this;
    }

    public InMemoryFileProvider WithUnreadableFile(string path) {
        _files[path] = () => throw new IOException($"File '{path}' is locked.");

        return this;
    }

    public InMemoryFileProvider Remove(string path) {
        _files.Remove(path);

        return this;
    }

    public void FireChange() {
        var previous = _changes;

        _changes = new CancellationTokenSource();
        previous.Cancel();
        previous.Dispose();
    }

    public IDirectoryContents GetDirectoryContents(string subpath) {
        DirectoryReadCount++;

        if (DirectoryException is not null) { throw DirectoryException; }

        var prefix = $"{subpath}/";
        var files = _files.Where(file => file.Key.StartsWith(prefix, StringComparison.Ordinal) &&
                                         !file.Key[prefix.Length..].Contains('/'))
                          .Select(IFileInfo (file) => new InMemoryFileInfo(file.Key[prefix.Length..], file.Value))
                          .ToList();

        return files.Count == 0 && !_directories.Contains(subpath)
            ? NotFoundDirectoryContents.Singleton
            : new InMemoryDirectoryContents(files);
    }

    public IFileInfo GetFileInfo(string subpath) {
        return _files.TryGetValue(subpath, out var content)
            ? new InMemoryFileInfo(SysPath.GetFileName(subpath), content)
            : new NotFoundFileInfo(subpath);
    }

    public IChangeToken Watch(string filter) {
        WatchCount++;

        return SupportsWatch
            ? new CancellationChangeToken(_changes.Token)
            : NullChangeToken.Singleton;
    }

    private sealed class InMemoryDirectoryContents(List<IFileInfo> files) : IDirectoryContents {
        public bool Exists => true;

        public IEnumerator<IFileInfo> GetEnumerator() {
            return files.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }
    }

    private sealed class InMemoryFileInfo(string name, Func<Stream> content) : IFileInfo {
        public bool Exists => true;
        public long Length => -1;
        public string? PhysicalPath => null;
        public string Name => name;
        public DateTimeOffset LastModified => DateTimeOffset.UnixEpoch;
        public bool IsDirectory => false;

        public Stream CreateReadStream() {
            return content();
        }
    }
}
