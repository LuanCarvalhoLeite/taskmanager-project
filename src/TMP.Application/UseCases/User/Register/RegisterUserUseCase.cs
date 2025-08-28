using FluentValidation.Results;
using TMP.Application.UseCases.Validations.UserValidations;
using TMP.Communication.Requests.User;
using TMP.Communication.Responses.User;
using TMP.Domain.Entities;
using TMP.Domain.Repositories;
using TMP.Domain.Repositories.User;
using TMP.Domain.Security.Cryptography;
using TMP.Domain.Security.Token;
using TMP.Exception.ExceptiosBase;
using TMP.Exception.Resources;

namespace TMP.Application.UseCases.User.Register;

public class RegisterUserUseCase : IRegisterUserUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncrypty _encrypty;
    private readonly ITokenGenerator _tokenGenerator;

    public RegisterUserUseCase(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork, IEncrypty encrypty, ITokenGenerator tokenGenerator)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
        _encrypty = encrypty;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<UsuarioResponseDto> ExecutarRegistro(RegisterUsuarioDto request)
    {
        await Validar(request);

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Email = request.Email,
            SenhaHash = _encrypty.Encrypt(request.Senha)
        };

        await _usuarioRepository.Registrar(usuario);
        await _unitOfWork.Commit();

        return new UsuarioResponseDto
        {
            Nome = usuario.Nome,
            Email = usuario.Email,
            Token = _tokenGenerator.GerarToken(usuario)
        };
    }

    private async Task Validar(RegisterUsuarioDto request)
    {
        var result = new RegisterValidator().Validate(request);

        var emailExist = await _usuarioRepository.EmailExist(request.Email);

        if (emailExist)
        {
            result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorUser.EMAIL_ALREADY_EXITS));
        }

        if (result.IsValid == false)
        {
            var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();

            throw new ErroNaValidacaoException(errorMessages);
        }
    }
}
