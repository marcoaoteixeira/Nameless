using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nameless.Logging;
using System.Text;
using Nameless.Contracts;
using Nameless.IO.FileManager;

namespace Nameless.EntityFrameworkCore.Seeder;

/// <summary>
///     Resource-based Database Seeder
/// </summary>
public abstract class ResourceFileDatabaseSeeder : IDatabaseSeeder {
    private readonly IFileManager _fileManager;

    /// <summary>
    ///     Gets the logger.
    /// </summary>
    protected ILogger Logger { get; }

    /// <summary>
    ///     Gets or sets the resource path.
    /// </summary>
    public abstract string FileRelativePath { get; }

    /// <summary>
    ///     Whether it should throw <see cref="MissingDatabaseSeederResourceFileException"/>
    ///     when resource is missing.
    /// </summary>
    public virtual bool ThrowOnMissingFile => false;

    /// <inheritdoc/>
    public abstract int Order { get; }

    /// <summary>
    ///     Base class constructor.
    /// </summary>
    /// <param name="fileManager">
    ///     The file manager.
    /// </param>
    /// <param name="logger">
    ///     The logger.
    /// </param>
    protected ResourceFileDatabaseSeeder(IFileManager fileManager, ILogger logger) {
        _fileManager = Throws.When.Null(fileManager);

        Logger = Throws.When.Null(logger);
    }

    /// <inheritdoc/>
    public async Task ExecuteAsync(DbContext dbContext, bool storeManagementOperation, CancellationToken cancellationToken) {
        using var logger = Logger.StartStopwatchLogger();

        var resourceFileContent = GetResourceFileContent();

        try {
            await ExecuteAsyncCore(
                dbContext,
                resourceFileContent,
                storeManagementOperation,
                cancellationToken
            ).SkipContextSync();
        }
        catch (Exception ex) {
            Log.ExecutionFailure(Logger, GetType().GetPrettyName(), ex);

            throw;
        }
    }

    /// <inheritdoc/>
    public void Execute(DbContext dbContext, bool storeManagementOperation) {
        using var logger = Logger.StartStopwatchLogger();

        var resourceFileContent = GetResourceFileContent();

        try {
            ExecuteCore(
                dbContext,
                resourceFileContent,
                storeManagementOperation
            );
        }
        catch (Exception ex) {
            Log.ExecutionFailure(Logger, GetType().GetPrettyName(), ex);

            throw;
        }
    }

    /// <summary>
    ///     Executes the database seeder async.
    /// </summary>
    /// <param name="dbContext">
    ///     The database context.
    /// </param>
    /// <param name="resourceFileContent">
    ///     The resource file content.
    /// </param>
    /// <param name="storeManagementOperation">
    ///     Whether it should store management operations.
    /// </param>
    /// <param name="cancellationToken">
    ///     The cancellation token.
    /// </param>
    /// <returns>
    ///     A <see cref="Task"/> representing the asynchronous method execution.
    /// </returns>
    protected abstract Task ExecuteAsyncCore(DbContext dbContext, string resourceFileContent, bool storeManagementOperation, CancellationToken cancellationToken);

    /// <summary>
    ///     Executes the database seeder.
    /// </summary>
    /// <param name="dbContext">
    ///     The database context.
    /// </param>
    /// <param name="resourceFileContent">
    ///     The resource file content.
    /// </param>
    /// <param name="storeManagementOperation">
    ///     Whether it should store management operations.
    /// </param>
    protected abstract void ExecuteCore(DbContext dbContext, string resourceFileContent, bool storeManagementOperation);

    private string GetResourceFileContent() {
        var file = _fileManager.GetFile(FileRelativePath);

        if (!file.Exists) {
            Log.MissingResourceFile(Logger, FileRelativePath);

            return ThrowOnMissingFile
                ? throw new MissingDatabaseSeederResourceFileException(FileRelativePath)
                : string.Empty;
        }

        using var stream = file.Open(FileMode.Open, FileAccess.Read);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        var content = reader.ReadToEnd();

        if (string.IsNullOrWhiteSpace(content)) {
            Log.EmptyResourceFile(Logger, FileRelativePath);
        }

        return content;
    }
}