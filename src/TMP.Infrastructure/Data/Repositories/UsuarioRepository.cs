
using Microsoft.EntityFrameworkCore;
using TMP.Domain.Entities;
using TMP.Domain.Repositories.User;

namespace TMP.Infrastructure.Data.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly TaskManagerProDbContext _context;

    public UsuarioRepository(TaskManagerProDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EmailExist(string email)
    {
        return await _context.Usuarios.AnyAsync(user => user.Email.Equals(email));
    }

    public async Task<Usuario?> GetUserByEmail(string email)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(user => user.Email.Equals(email));
    }

    public async Task Registrar(Usuario user)
    {
        await _context.Usuarios.AddAsync(user);
    }
}
