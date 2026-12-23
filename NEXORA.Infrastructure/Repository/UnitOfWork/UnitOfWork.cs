using NEXORA.Application.Interfaces;
using NEXORA.Infrastructure.Data;

namespace NEXORA.Infrastructure.Repository.UnitOfWork;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            await operation();
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}