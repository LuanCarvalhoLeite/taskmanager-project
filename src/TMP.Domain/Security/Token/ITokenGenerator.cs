using TMP.Domain.Entities;

namespace TMP.Domain.Security.Token;

public interface ITokenGenerator
{
    string GerarToken(Usuario user);
}
