using Shopping.Models;

namespace Shopping.Services
{
    public interface ITokenService
    {
        string GenerateToken(AppUser user);

    }
}
