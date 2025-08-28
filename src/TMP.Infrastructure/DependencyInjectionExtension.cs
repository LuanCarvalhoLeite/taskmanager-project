
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TMP.Domain.Repositories;
using TMP.Domain.Repositories.User;
using TMP.Domain.Security.Cryptography;
using TMP.Domain.Security.Token;
using TMP.Infrastructure.Data;
using TMP.Infrastructure.Data.Repositories;
using TMP.Infrastructure.Security.Cryptography;
using TMP.Infrastructure.Security.Token;

namespace TMP.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfra(this IServiceCollection services, IConfiguration configuration)
    {
        //DbContext
        services.AddDbContext<TaskManagerProDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        //Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        //Security
        services.AddScoped<IEncrypty, Encrypty>();
        AddToken(services, configuration);

    }
    private static void AddToken(IServiceCollection services, IConfiguration configuration)
    {
        var signingKey = configuration.GetValue<string>("Jwt:Key")!;
        var issuer = configuration.GetValue<string>("Jwt:Issuer")!;
        var audience = configuration.GetValue<string>("Jwt:Audience")!;
        var expirationTime = configuration.GetValue<uint>("Jwt:ExpirationTime")!;

        services.AddScoped<ITokenGenerator>(config => new TokenGenerator(signingKey, issuer, audience, expirationTime));
    }
}
