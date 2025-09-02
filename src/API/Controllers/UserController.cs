using Application.Abstractions.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;
using Shared;


namespace Webly.Controllers
{
    public class UserController(IUserService userService, IAuthService authService) : BaseController
    {

        [HttpPost]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateUser([FromBody] UserDto request)
        {
            var response = await userService.CreateUser(request);
            if (response.IsFailure)
                return BadRequest(response.Error);

            return StatusCode(201, response);

        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(Result<AuthenticationResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] AuthenticationRequest request)
        {
            var response = await authService.Login(request);
            if (response.IsFailure)
                return BadRequest(response.Error);

            return Ok(response);
        }


        [HttpPost("login/google")]
        [ProducesResponseType(typeof(Result<AuthenticationResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginWithGoogle([FromBody] GoogleAuthRequest request)
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                     request.Token,
                     new GoogleJsonWebSignature.ValidationSettings()
                     {
                         Audience = new[] { "306518438820-7cts4tabvho91feneum9dqeb7qn3fk79.apps.googleusercontent.com" } // Validate against your Google ClientId
                     });

            var email = payload.Email;
            var name = payload.Name;
            var picture = payload.Picture;

            var response = await authService.LoginWithGoogle(new GoogleAuthenticationRequest { Email = email });
            if (response.IsFailure)
                return BadRequest(response.Error);

            return Ok(response);
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(Result<RefreshTokenResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RefreshTokenAsync([FromBody] RefreshTokenDto request)
        {
            var response = await authService.RefreshTokenAsync(request);
            if (response.IsFailure)
                return BadRequest(response.Error);
            return Ok(response);
        }


    }


}
