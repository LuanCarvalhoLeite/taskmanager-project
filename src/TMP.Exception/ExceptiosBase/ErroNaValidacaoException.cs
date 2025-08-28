

using System.Net;

namespace TMP.Exception.ExceptiosBase;

public class ErroNaValidacaoException : TaskManagerProException
{
    private readonly List<string> _errors;

    public ErroNaValidacaoException(List<string> errorMessages) : base(string.Empty)
    {
        _errors = errorMessages;
    }

    public override int StatusCode => (int)HttpStatusCode.BadRequest;

    public override List<string> GetErrors()
    {
        return _errors;
    }
}
