using Shared;

namespace Application.Abstractions.Services
{
    public interface IAuthService
    {
        Task<Result<AuthenticationResponse>> Login(AuthenticationRequest request);
        Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenDto request);
        Task<Result<AuthenticationResponse>> LoginWithGoogle(GoogleAuthenticationRequest request);
    }
}