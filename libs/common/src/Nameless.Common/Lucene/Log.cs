using Microsoft.Extensions.Logging;

namespace Nameless.Lucene;

/// <summary>
///     Class provides a container for logging delegates, this approach provides the
///     best performance by eliminating boxing, temporary allocations, and message
///     template parsing at runtime.
///     See <a href="https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/high-performance-logging">High-Performance Logging .NET</a>
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class Log {
    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while executing inserting documents into index '{IndexName}'."
    )]
    internal static partial void InsertDocumentsFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while deleting documents from index '{IndexName}'."
    )]
    internal static partial void DeleteDocumentsFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while updating document from index '{IndexName}'."
    )]
    internal static partial void UpdateDocumentFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while searching documents in index '{IndexName}'."
    )]
    internal static partial void SearchDocumentsFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while counting documents from index '{IndexName}'."
    )]
    internal static partial void CountDocumentsFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while rolling back action on index '{IndexName}'."
    )]
    internal static partial void RollbackFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while saving changes to index '{IndexName}'."
    )]
    internal static partial void SaveChangesFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while creating FS directory for index '{IndexName}'."
    )]
    internal static partial void CreateFsDirectoryFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);

    [LoggerMessage(
        level: LogLevel.Error,
        message: "[{Tag}] Unexpected error occurred while retrieving index reader instance for index '{IndexName}'."
    )]
    internal static partial void RetrieveIndexReaderFailure(ILogger logger, string indexName, Exception? ex = null, string? tag = Me);
}
