using CampusTrack.Domain.Entities;

namespace CampusTrack.Application.Interfaces.IService
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresOn) CreateToken(User user);
    }
}
