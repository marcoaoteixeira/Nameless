namespace Nameless.Testing.Tools.Resources;

/// <summary>
///     File Resource
/// </summary>
public sealed class PhysicalResource : Resource, IDisposable, IAsyncDisposable {
    private Stream? _stream;
    private bool _disposed;

    /// <inheritdoc/>
    public override bool Exists => SysFile.Exists(Path);

    /// <summary>
    ///     Whether it should delete the resource on dispose.
    /// </summary>
    public bool DeleteOnDispose { get; }

    /// <summary>
    ///     Initializes a new instance of <see cref="PhysicalResource"/> class.
    /// </summary>
    /// <param name="path">
    ///     The path.
    /// </param>
    /// <param name="deleteOnDispose">
    ///     Whether it should delete the resource on dispose.
    /// </param>
    public PhysicalResource(string path, bool deleteOnDispose = true) : base(path) {
        DeleteOnDispose = deleteOnDispose;
    }

    /// <summary>
    ///     Destructor
    /// </summary>
    ~PhysicalResource() {
        Dispose(disposing: false);
    }

    /// <inheritdoc/>
    public override Stream Open() {
        BlockAccessAfterDispose();

        return SysFile.Open(
            Path,
            FileMode.OpenOrCreate,
            FileAccess.ReadWrite,
            FileShare.ReadWrite
        );
    }

    /// <inheritdoc/>
    public override string GetContent() {
        BlockAccessAfterDispose();

        return base.GetContent();
    }

    /// <inheritdoc />
    public void Dispose() {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync() {
        await DisposeAsyncCore().ConfigureAwait(continueOnCapturedContext: false);

        Dispose(disposing: false);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing) {
        if (_disposed) { return; }

        if (disposing) {
            _stream?.Dispose();
        }

        _stream = null;

        Destroy();

        _disposed = true;
    }

    private async ValueTask DisposeAsyncCore() {
        if (_stream is not null) {
            await _stream.DisposeAsync()
                         .ConfigureAwait(continueOnCapturedContext: false);

            _stream = null;
        }
    }

    private void BlockAccessAfterDispose() {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    private void Destroy() {
        if (!DeleteOnDispose) { return; }

        try { if (SysFile.Exists(Path)) { SysFile.Delete(Path); } }
        catch { /* swallow */ }
    }
}
