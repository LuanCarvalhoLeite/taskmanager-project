
using TMP.Communication.Requests.User;
using TMP.Communication.Responses.User;

namespace TMP.Application.UseCases.User.Login;

public interface ILoginUserUseCase
{
    Task<UsuarioResponseDto> ExecutarLogin(LoginUsuarioDto request);
}
