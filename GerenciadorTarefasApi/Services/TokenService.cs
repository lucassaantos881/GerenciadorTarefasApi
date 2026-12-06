using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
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

        public string GerarRefreshToken()
        {
            var secureRandomBytes = new byte[128];

            using var randomNumberGenerator = RandomNumberGenerator.Create();

            randomNumberGenerator.GetBytes(secureRandomBytes);

            var refreshToken = Convert.ToBase64String(secureRandomBytes);

            return refreshToken;
        }

        public ClaimsPrincipal ObterPrincipalDoTokenExpirado(string token, IConfiguration config)
        { 
            var secretKey = config["JWT:SecretKey"]
                ?? throw new InvalidOperationException("Chave secreta JWT não configurada.");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true, //Garante que o token foi assinado com a chave correta
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateLifetime = false // Permitir a validação de tokens expirados
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            //Valida se o token é um JWT e se foi assinado com o algoritmo correto
            if(securityToken is not JwtSecurityToken jwtSecurityToken || 
                !jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha256, 
                    StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Token inválido");
            }

            //Devolve a identidade do usuário (contendo suas clains) para a aplicação.
            return principal;  


        }
    }
}
