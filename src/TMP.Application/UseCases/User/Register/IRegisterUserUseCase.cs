using TMP.Communication.Requests.User;
using TMP.Communication.Responses.User;

namespace TMP.Application.UseCases.User.Register;

public interface IRegisterUserUseCase
{
    Task<UsuarioResponseDto> ExecutarRegistro(RegisterUsuarioDto request);
}
