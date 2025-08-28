

using System.Net;

namespace TMP.Exception.ExceptiosBase;

public class InvalidLoginException : TaskManagerProException
{
    public InvalidLoginException(string message) : base(message)
    {
    }

    public override int StatusCode => (int)HttpStatusCode.Unauthorized;

    public override List<string> GetErrors()
    {
        return [Message];
    }
}
