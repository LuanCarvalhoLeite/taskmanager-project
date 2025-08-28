
using Microsoft.Extensions.DependencyInjection;
using TMP.Application.UseCases.User.Login;
using TMP.Application.UseCases.User.Register;

namespace TMP.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        //UseCases
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<ILoginUserUseCase, LoginUserUseCase>();
    }
}
