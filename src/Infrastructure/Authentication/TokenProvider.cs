using Application.Authentication;
using Domain.Users;
using Infrastructure.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Shared;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Authentication
{
    public class TokenProvider(UserManager<User> userManager, ApplicationDbContext todoContext, IHttpContextAccessor httpContextAccessor) : ITokenProvider
    {
        public async Task<GenerateAccessTokenResponse> GenerateAccessToken(User user)
        {
            var userClaims = await userManager.GetClaimsAsync(user);
            var roles = await userManager.GetRolesAsync(user);

            List<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                    new Claim(ClaimTypes.Email, user.Email!),
                    new Claim(ClaimTypes.Role, roles[0]),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),

                };
            //read harcoded values from config
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsASecretKeyForJwtSigning12345!"));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            int tokenLifeTime = 3600;
            DateTime expiresOnUtc = DateTime.UtcNow.AddSeconds(tokenLifeTime);
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: "https://localhost:7024",
                audience: "https://localhost:7024",
                claims: claims,
                expires: expiresOnUtc,
                signingCredentials: signingCredentials);
            return new GenerateAccessTokenResponse { AccessToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken), ExpiresIn = tokenLifeTime };

        }


        public RefreshToken GenerateRefreshToken(string userId)
        {
            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
                Expires = DateTime.UtcNow.AddDays(7),
                UserId = userId
            };

        }

        //use this to address security converns
        //eg when user keeps generating refreshtokens, when active ones are still in the db
        //or, you can use a background job to clear expired refresh tokens in the db
        public async Task<bool> RevokeRefreshToken(Guid userId)
        {
            //if (userId != GetCurrentUserId())
            //{
            //    throw new ApiException("You can't do this");
            //}

            //delete refresh tokens
            await todoContext.RefreshTokens
                .Where(x => x.UserId == userId.ToString())
                .ExecuteDeleteAsync();

            return true;
        }

        private Guid? GetCurrentUserId()
        {
            return Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier),
                out Guid parsed)
                ? parsed : null;
        }
    }
}
