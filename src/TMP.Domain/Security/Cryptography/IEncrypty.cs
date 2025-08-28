
namespace TMP.Domain.Security.Cryptography;

public interface IEncrypty
{
    string Encrypt(string password);
    bool Verify(string password, string passwordHash);
}
