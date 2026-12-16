using Microsoft.EntityFrameworkCore.Diagnostics;
using Nameless.Contracts;
using Nameless.EntityFrameworkCore.Entities;
using EntityState = Microsoft.EntityFrameworkCore.EntityState;

namespace Nameless.EntityFrameworkCore;

/// <summary>
///     Interceptor used to fill auditable properties for an entity.
/// </summary>
public class AuditableSaveChangesInterceptor : SaveChangesInterceptor {
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of <see cref="AuditableSaveChangesInterceptor"/> class.
    /// </summary>
    /// <param name="timeProvider">
    ///     The time provider.
    /// </param>
    public AuditableSaveChangesInterceptor(TimeProvider timeProvider) {
        _timeProvider = Throws.When.Null(timeProvider);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) {
        var dbContext = eventData.Context;
        if (dbContext is null) {
            throw new InvalidOperationException("There is no database context available at the moment.");
        }

        var entries = dbContext.ChangeTracker.Entries<EntityBase>();
        var now = _timeProvider.GetUtcNow();

        foreach (var entry in entries) {
            switch (entry.State) {
                case EntityState.Added:
                    entry.Entity.CreationDate = now;
                    break;
                case EntityState.Modified:
                    entry.Entity.CreationDate ??= now;
                    entry.Entity.ModificationDate = now;
                    break;
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}