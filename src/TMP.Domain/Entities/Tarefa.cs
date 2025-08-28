
using TMP.Domain.Enums;

namespace TMP.Domain.Entities;

public class Tarefa
{
    public Guid Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public Status Status { get; set; } = Status.Pendente;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataConclusao { get; set; }

    public Guid UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
