using CcrpmBackend.Models;

namespace CcrpmBackend.Services
{
    public interface ITokenService
    {
        string CreateToken(User user, List<string> roles);
    }
}