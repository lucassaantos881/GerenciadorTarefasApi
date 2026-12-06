using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasCore.DTO_s.AuthDTO_s
{
    public class LoginUsuarioDto
    {

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string? Senha { get; set; }
    }
}
