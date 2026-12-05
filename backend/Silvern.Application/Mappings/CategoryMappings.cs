using Silvern.Application.DTOs.Response.Categories;
using Silvern.Domain.Entities;

namespace Silvern.Application.Mappings;

public static class CategoryMappings
{
    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(category.Id, category.Name);
    }
}
