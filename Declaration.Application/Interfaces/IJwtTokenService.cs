using Declaration.Domain.Entity.Security;

namespace Declaration.Application.Interfaces
{
    public interface IJwtTokenService
    {
        string CreateToken(AppUser user, IEnumerable<string> roles);
    }
}
