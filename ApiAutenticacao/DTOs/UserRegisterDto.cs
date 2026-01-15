using System.ComponentModel.DataAnnotations;

namespace ApiAutenticacao.DTOs;

public class UserRegisterDto
{
    [Required(ErrorMessage = "O nome é obrigatório!")]
    [StringLength(100,ErrorMessage = "O nome deve ter até 100 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O email é obrigatório!")]
    [EmailAddress(ErrorMessage = "O email informado é inválido!")]
    public string Email { get; set; }

    [Required(ErrorMessage = "A senha é obrigatória!")]
    [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    public string Password { get; set; }

}
