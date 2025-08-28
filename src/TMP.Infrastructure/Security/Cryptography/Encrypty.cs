
using TMP.Domain.Security.Cryptography;

namespace TMP.Infrastructure.Security.Cryptography;

public class Encrypty : IEncrypty
{
    public string Encrypt(string password)
    {
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        return passwordHash;
    }

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);

}
