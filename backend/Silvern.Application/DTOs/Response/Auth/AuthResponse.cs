namespace Silvern.Application.DTOs.Response.Auth;

public record AuthResponse(string Token, DateTime ExpiresAt, UserResponse User);
