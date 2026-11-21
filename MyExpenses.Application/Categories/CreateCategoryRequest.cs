using System.ComponentModel.DataAnnotations;

namespace MyExpenses.Application.Categories;

public record CreateCategoryRequest(
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede tener mas de 50 caracteres.")]
    string Name,

    [StringLength(200, ErrorMessage = "La descripcion no puede tener más de 200 caracteres.")]
    string? Description);