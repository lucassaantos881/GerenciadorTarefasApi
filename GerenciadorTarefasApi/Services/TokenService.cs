using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GerenciadorTarefasApi.Services
{
    public class TokenService : ITokenService
    {
        public JwtSecurityToken GerarAcessoToken(IEnumerable<Claim> claims, IConfiguration config)
        {
            var key = config["JWT:SecretKey"]
                 ?? throw new InvalidOperationException("Chave secreta JWT não configurada.");

            var privateKey = Encoding.UTF8.GetBytes(key);

            var signingCredentials = new SigningCredentials(
                new SymmetricSecurityKey(privateKey),
                SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(
                    config.GetSection("JWT").GetValue<double>("TokenValidityInMinutes")
                ),
                Audience = config["JWT:ValidAudience"],
                Issuer = config["JWT:ValidIssuer"],
                SigningCredentials = signingCredentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateJwtSecurityToken(tokenDescriptor);

            return token;
        }
    }
}
