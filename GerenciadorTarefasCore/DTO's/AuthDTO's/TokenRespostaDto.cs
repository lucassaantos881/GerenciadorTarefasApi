using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciadorTarefasCore.DTO_s.AuthDTO_s
{
    public class TokenRespostaDto
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        
    }
}
