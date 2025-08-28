
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TMP.Domain.Entities;
using TMP.Domain.Security.Token;

namespace TMP.Infrastructure.Security.Token;

public class TokenGenerator : ITokenGenerator
{
    private readonly string _signingKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly uint _expirationTime;

    public TokenGenerator(string signingKey, string issuer, string audience, uint expirationTime)
    {
        _signingKey = signingKey;
        _issuer = issuer;
        _audience = audience;
        _expirationTime = expirationTime;
    }
    public string GerarToken(Usuario user)
    {
        var key = Encoding.UTF8.GetBytes(_signingKey);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("nome", user.Nome)
        };

        var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expirationTime),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
