using TMP.Communication.Requests.User;
using TMP.Communication.Responses.User;
using TMP.Domain.Repositories.User;
using TMP.Domain.Security.Cryptography;
using TMP.Domain.Security.Token;
using TMP.Exception.ExceptiosBase;
using TMP.Exception.Resources;

namespace TMP.Application.UseCases.User.Login;

public class LoginUserUseCase : ILoginUserUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IEncrypty _encrypty;
    private readonly ITokenGenerator _tokenGenerator;

    public LoginUserUseCase(IUsuarioRepository usuarioRepository, IEncrypty encrypty, ITokenGenerator tokenGenerator)
    {
        _usuarioRepository = usuarioRepository;
        _encrypty = encrypty;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<UsuarioResponseDto> ExecutarLogin(LoginUsuarioDto request)
    {
        var user = await _usuarioRepository.GetUserByEmail(request.Email);

        if(user is null)
        {
            throw new InvalidLoginException(ResourceErrorUser.LOGIN_INVALID);
        }

        var senhaValida = _encrypty.Verify(request.Senha, user.SenhaHash);

        if (senhaValida == false)
        {
            throw new InvalidLoginException(ResourceErrorUser.LOGIN_INVALID);
        }

        return new UsuarioResponseDto
        {
            Nome = user.Nome,
            Email = user.Email,
            Token = _tokenGenerator.GerarToken(user)
        };
    }
}
