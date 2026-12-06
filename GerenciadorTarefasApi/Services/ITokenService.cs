using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GerenciadorTarefasApi.Services
{
    public interface ITokenService
    {
        JwtSecurityToken GerarAcessoToken(IEnumerable<Claim> claims, IConfiguration config);

        string GerarRefreshToken();
        ClaimsPrincipal ObterPrincipalDoTokenExpirado(string token, IConfiguration config);
    }
}
