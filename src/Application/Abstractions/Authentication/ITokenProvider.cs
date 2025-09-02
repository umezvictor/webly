using Domain.Users;
using Shared;

namespace Application.Authentication
{
    public interface ITokenProvider
    {
        Task<GenerateAccessTokenResponse> GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken(string userId);
        Task<bool> RevokeRefreshToken(Guid userId);
    }
}