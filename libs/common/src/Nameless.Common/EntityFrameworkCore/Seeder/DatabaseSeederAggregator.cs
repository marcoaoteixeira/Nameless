using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nameless.Contracts;
using Nameless.Logging;
using Nameless.Registration;

namespace Nameless.EntityFrameworkCore.Seeder;

/// <summary>
///     Database Seeder Aggregator.
/// </summary>
[SkipAssemblyScan]
public class DatabaseSeederAggregator : IDatabaseSeeder {
    private readonly IEnumerable<IDatabaseSeeder> _seeders;
    private readonly ILogger<DatabaseSeederAggregator> _logger;

    /// <inheritdoc />
    public int Order => int.MinValue;

    /// <summary>
    ///     Initializes a new instance of
    ///     <see cref="DatabaseSeederAggregator"/> class.
    /// </summary>
    /// <param name="seeders">
    ///     The internal database seeders.
    /// </param>
    /// <param name="logger">
    ///     The logger.
    /// </param>
    public DatabaseSeederAggregator(IEnumerable<IDatabaseSeeder> seeders, ILogger<DatabaseSeederAggregator> logger) {
        _seeders = Throws.When.Null(seeders).OrderBy(seeder => seeder.Order);
        _logger = Throws.When.Null(logger);
    }

    /// <inheritdoc />
    public async Task ExecuteAsync(DbContext dbContext, bool storeManagementOperation, CancellationToken cancellationToken) {
        using var logger = _logger.StartStopwatchLogger();

        var currentSeeder = string.Empty;

        try {
            foreach (var seeder in _seeders) {
                currentSeeder = seeder.GetType().GetPrettyName();

                logger.Write($"Starting seeder: {currentSeeder}");

                await seeder.ExecuteAsync(dbContext, storeManagementOperation, cancellationToken)
                            .SkipContextSync();

                logger.Write($"Seeder {currentSeeder} finished.");
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) {
            Log.ExecutionFailure(_logger, currentSeeder, ex);

            throw;
        }
    }

    /// <inheritdoc />
    public void Execute(DbContext dbContext, bool storeManagementOperation) {
        using var logger = _logger.StartStopwatchLogger();

        var currentSeeder = string.Empty;

        try {
            foreach (var seeder in _seeders) {
                currentSeeder = seeder.GetType().GetPrettyName();

                logger.Write($"Starting seeder: {currentSeeder}");

                seeder.Execute(dbContext, storeManagementOperation);

                logger.Write($"Seeder {currentSeeder} finished.");
            }

            dbContext.SaveChanges();
        }
        catch (Exception ex) {
            Log.ExecutionFailure(_logger, currentSeeder, ex);

            throw;
        }
    }
}