
namespace TMP.Domain.Repositories;

public interface IUnitOfWork
{
    Task Commit();
}
