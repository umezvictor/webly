using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TestSuite.IntegrationTests.Constants;

namespace TestSuite.IntegrationTests.Helpers
{
    //make sure the issuer, audience and signing key match those in the main api project appsettings.json
    internal static class TokenGenerator
    {
        public static string GenerateAccessToken(string role, string userId)
        {
            List<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, TestUserConstants.FirstName),
                    new Claim(ClaimTypes.Email, TestUserConstants.Email),
                    new Claim(ClaimTypes.Role, role),
                    new Claim(ClaimTypes.NameIdentifier, userId),

                };
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsASecretKeyForJwtSigning12345!"));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            int tokenLifeTime = 3600;
            DateTime expiresOnUtc = DateTime.UtcNow.AddSeconds(tokenLifeTime);
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: "https://localhost:7024", //read from config
                audience: "https://localhost:7024",
                claims: claims,
                expires: expiresOnUtc,
                signingCredentials: signingCredentials);
            var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            return token;

        }
    }
}
//push