
using Microsoft.EntityFrameworkCore;
using TMP.Domain.Entities;

namespace TMP.Infrastructure.Data;

public class TaskManagerProDbContext : DbContext
{
    public TaskManagerProDbContext(DbContextOptions<TaskManagerProDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Tarefa> Tarefas { get; set; }
}
