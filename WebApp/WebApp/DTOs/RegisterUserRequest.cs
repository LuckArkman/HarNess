using System.ComponentModel.DataAnnotations;

namespace WebApp.DTOs;

public record RegisterUserRequest(
    [Required(ErrorMessage = "O TenantId é obrigatório.")] 
    Guid TenantId,

    [Required(ErrorMessage = "O nome é obrigatório.")] 
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")] 
    string Name,

    [Required(ErrorMessage = "O e-mail é obrigatório.")] 
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")] 
    string Email,

    [Required(ErrorMessage = "A senha é obrigatória.")] 
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")] 
    string Password,

    string? Role = "User"
);