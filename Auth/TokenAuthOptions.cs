
namespace UserManagementAPI.Auth;

public class TokenAuthOptions
{
    public List<string> ValidTokens { get; set; } = new();
    public List<string> AnonymousPaths { get; set; } = new() { "/swagger" }; // allow Swagger
}
