using System.ComponentModel.DataAnnotations;

namespace MyExpenses.Application.Auth;

public record RegisterRequest(
  [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50)]
    string Name,

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [StringLength(100)]
    string Email,

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres.")]
    string Password);