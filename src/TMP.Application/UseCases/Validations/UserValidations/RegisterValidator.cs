
using FluentValidation;
using TMP.Communication.Requests.User;
using TMP.Exception.Resources;

namespace TMP.Application.UseCases.Validations.UserValidations;

public class RegisterValidator : AbstractValidator<RegisterUsuarioDto>
{
    public RegisterValidator()
    {
        RuleFor(user => user.Nome).NotEmpty().WithMessage(ResourceErrorUser.NAME_EMPTY);
        RuleFor(user => user.Email)
            .NotEmpty()
            .WithMessage(ResourceErrorUser.EMAIL_EMPTY)
            .EmailAddress()
            .When(user => string.IsNullOrWhiteSpace(user.Email) == false, ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorUser.EMAIL_INVALID);

        RuleFor(user => user.Senha).SetValidator(new PasswordValidator<RegisterUsuarioDto>());
    }
}
