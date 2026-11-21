using System;
using System.Collections.Generic;
using System.Text;

namespace MyExpenses.Application.Categories;

public record UpdateCategoryRequest(string Name, string? Description);