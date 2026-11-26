using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user, IList<string> roles);
    }
}