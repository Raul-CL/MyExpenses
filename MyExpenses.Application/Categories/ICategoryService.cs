using System;
using System.Collections.Generic;
using System.Text;

namespace MyExpenses.Application.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken);
}
