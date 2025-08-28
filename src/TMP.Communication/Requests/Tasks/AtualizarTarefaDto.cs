
using TMP.Communication.Enum;

namespace TMP.Communication.Requests.Tasks;

public class AtualizarTarefaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public Status Status { get; set; }
}
