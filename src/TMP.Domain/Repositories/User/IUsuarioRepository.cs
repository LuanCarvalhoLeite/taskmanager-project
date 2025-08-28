using TMP.Domain.Entities;

namespace TMP.Domain.Repositories.User;

public interface IUsuarioRepository
{
    Task Registrar(Usuario user);

    Task<bool> EmailExist(string email);

    Task<Usuario?> GetUserByEmail(string email);
}
