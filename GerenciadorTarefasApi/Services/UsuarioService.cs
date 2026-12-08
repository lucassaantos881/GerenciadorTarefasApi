using GerenciadorTarefasApi.Repository;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.DTO_s.Mappings;
using GerenciadorTarefasApi.Pagination;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GerenciadorTarefasCore.DTO_s.AuthDTO_s;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace GerenciadorTarefasApi.Services
{
    public class UsuarioService : IUsuarioService
    {

        private readonly UserManager<Usuario> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public UsuarioService(UserManager<Usuario> userManager, ITokenService tokenService, IConfiguration configuration)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<UsuarioDto> AdicionarUsuarioAsync(UsuarioDto usuarioDto)
        {
            var usuario = new Usuario{
                Nome = usuarioDto.Nome,
                Email = usuarioDto.Email,
                UserName = usuarioDto.Email
            };

            var resultado = await _userManager.CreateAsync(usuario);

            if(!resultado.Succeeded)
            {
                var erros = string.Join(", ", resultado.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Erro ao criar o usuario: {erros}");
            }

            return usuario.ToUsuarioDto();
        }

        public async Task RegistrarUsuarioAsync(RegistroUsuarioDto registroDTO)
        {
            var emailExiste = await _userManager.FindByEmailAsync(registroDTO.Email);

            if(emailExiste != null)
            {
                throw new InvalidOperationException("Email já existente");
            }

            var usuarioExiste = await _userManager.FindByNameAsync(registroDTO.NomeUsuario);

            if(usuarioExiste != null)
            {
                throw new InvalidOperationException("Nome de usuário já existente");
            }

            var usuario = new Usuario
            {
                Nome = registroDTO.NomeCompleto,
                Email = registroDTO.Email,
                UserName = registroDTO.NomeUsuario,

                //Gera um novo código para o usuário, onde a cada alteração de senha, o código é alterado
                SecurityStamp = Guid.NewGuid().ToString()
            };

            //Cria o usuário e adiciona a senha ao usuário
            var resultado = await _userManager.CreateAsync(usuario, registroDTO.Senha!);

            if(!resultado.Succeeded)
            {
                var erros = string.Join(", ", resultado.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Erro ao criar o usuario: {erros}");
            }
        }

        public async Task<TokenRespostaDto> LoginAsync(LoginUsuarioDto loginDTO)
        {
            var usuario = await _userManager.FindByEmailAsync(loginDTO.Email);
            
            if(usuario == null || !await _userManager.CheckPasswordAsync(usuario, loginDTO.Senha))
            {
                throw new UnauthorizedAccessException("Email ou senha inválidos.");
            }

            //Busca os papéis do usuário para incluir no token JWT
            var userRoles = await _userManager.GetRolesAsync(usuario);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.UserName!),
                new Claim(ClaimTypes.Email, usuario.Email!),
                new Claim(ClaimTypes.NameIdentifier, usuario.Id),
                
                //Adiciona os papéis do usuário como claims
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach(var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var token = _tokenService.GerarAcessoToken(authClaims, _configuration);

            var refreshToken = _tokenService.GerarRefreshToken();

            // Descarta a validação booleana, convertendo o valor de saída para uma variavel inteira. Se a conversão falhar, refreshTokenValidityInDays será 0.
            _ = int.TryParse(_configuration["JWT:TokenValidityInMinutes"], out int refreshTokenValidityInMinutes);

            usuario.RefreshToken = refreshToken;
            usuario.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(refreshTokenValidityInMinutes);


            await _userManager.UpdateAsync(usuario);

            return new TokenRespostaDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = refreshToken
            };
        }

        public async Task<TokenRespostaDto> RefreshTokenAsync(TokenRespostaDto tokenDto)
        {
            //Valida se o AcessToken e o RefreshToken são válidos
            if (tokenDto is null || 
                string.IsNullOrWhiteSpace(tokenDto.AccessToken) || 
                string.IsNullOrWhiteSpace(tokenDto.RefreshToken))
            {
                throw new InvalidOperationException("O token de acesso e o token de atualização são inválidos.");
            }

            //Obtém a identidade do usuário a partir do token de acesso expirado
            var principal = _tokenService.ObterPrincipalDoTokenExpirado(tokenDto.AccessToken, _configuration);

            var username = principal?.Identity?.Name;

            if(string.IsNullOrWhiteSpace(username))
            {
                throw new UnauthorizedAccessException("Token de acesso inválido");
            }

            var usuario= await _userManager.FindByNameAsync(username!);

            if(usuario == null)
            {
                throw new UnauthorizedAccessException("Usuário não encontrado.");
            }

            if(usuario.RefreshToken != tokenDto.RefreshToken)
            {
                throw new UnauthorizedAccessException("Token de atualização inválido ou expirado.");
            }

            if(usuario.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Token de atualização inválido ou expirado.");
            }

            //Gera o novo AcessToken e RefreshToken para aquele usuário, e atualiza o RefreshToken no banco de dados.
            var tokenGerado = _tokenService.GerarAcessoToken(principal.Claims.ToList(), _configuration);
            
            var novoRefreshToken = _tokenService.GerarRefreshToken();

            usuario.RefreshToken = novoRefreshToken;
            await _userManager.UpdateAsync(usuario);

            return new TokenRespostaDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(tokenGerado),
                RefreshToken = novoRefreshToken
            };

        }

        public async Task RevokeAsync(string usuario)
        {

            var usuarioLocalizado = await _userManager.FindByNameAsync(usuario);

            if(usuarioLocalizado == null)
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }

            //Revoga o RefreshToken do usuário, retirando as permissões de acesso até o AcessToken expirar.
            usuarioLocalizado.RefreshToken = null;
            await _userManager.UpdateAsync(usuarioLocalizado);
        }

        public async Task<bool> AtualizarUsuarioAsync(string id, UsuarioDto usuarioDto)
        {
                var usuario = await _userManager.FindByIdAsync(id);
                if (usuario == null) return false;

                usuario.Nome = usuarioDto.Nome;

                if(usuario.Email != usuarioDto.Email)
                {
                    await _userManager.SetEmailAsync(usuario, usuarioDto.Email);
                    await _userManager.SetUserNameAsync(usuario, usuarioDto.Email);
            }

                var resultado = await _userManager.UpdateAsync(usuario);
                return resultado.Succeeded;

        }

        public async Task<bool> DeletarUsuarioAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return false;

            var resultado = await _userManager.DeleteAsync(usuario);
            return resultado.Succeeded;
        }

        public async Task<IEnumerable<UsuarioDto>> ObterTodosUsuariosAsync()
        {
           
           var usuarios = await _userManager.Users
                .AsNoTracking()
                .ToListAsync();

           return usuarios.Select(u => u.ToUsuarioDto());

        }

        public async Task<IEnumerable<UsuarioDto>> ObterUsuariosPaginadoAsync(GerenciadorParameter parameter)
        {          
            var usuarios = await _userManager.Users
                .OrderBy(u => u.Nome)
                .Skip((parameter.PageNumber - 1) * parameter.PageSize)
                .Take(parameter.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return usuarios.Select(u => u.ToUsuarioDto());  
        }

        public async Task<UsuarioDto> ObterUsuarioPorIdAsync(string id)
        {
            if(string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentOutOfRangeException("O ID do usuário deve ser um valor válido.");
            }

            var usuario = await _userManager.FindByIdAsync(id);
            return usuario?.ToUsuarioDto();
        }
    }
}
