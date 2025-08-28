
using TMP.Domain.Repositories;

namespace TMP.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagerProDbContext _context;

    public UnitOfWork(TaskManagerProDbContext context)
    {
        _context = context;
    }

    public async Task Commit()
    {
        await _context.SaveChangesAsync();
    }
}
