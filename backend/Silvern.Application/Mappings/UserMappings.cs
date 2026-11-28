using Silvern.Application.DTOs.Response.Auth;
using Silvern.Domain.Entities;

namespace Silvern.Application.Mappings;

public static class UserMappings
{
    public static UserResponse ToResponse(this User user)
    {
        return new UserResponse(user.Id, user.Name, user.Email, user.CreatedAt);
    }
}
