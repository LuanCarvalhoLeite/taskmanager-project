
namespace TMP.Exception.ExceptiosBase;

public abstract class TaskManagerProException : SystemException
{
    protected TaskManagerProException(string message) : base(message) { }

    public abstract int StatusCode { get; }
    public abstract List<string> GetErrors();
}
