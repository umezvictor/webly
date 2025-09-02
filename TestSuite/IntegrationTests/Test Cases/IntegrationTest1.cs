using Application.Features.Todos.Commands.Create;
using Shared;
using Shared.Enums;
using Shouldly;
using System.Net;
using System.Net.Http.Json;
using TestSuite.IntegrationTests.Constants;
using TestSuite.IntegrationTests.Helpers;

namespace TestSuite.IntegrationTests
{
    public class IntegrationTest1 : BaseFunctionalTest
    {
        public IntegrationTest1(CustomWebApplicationFactory factory) : base(factory)
        {

        }

        [Fact]
        public async Task Test1()
        {
            // Arrange
            //created a new user because I need a valid the user id in the database for the foreign key constraint
            var userResult = await CreateUser();
            var userId = userResult.Value;

            var request = new CreateTodoCommand
            {
                Title = "Test Todo",
                UserId = Guid.Parse(userId)
            };

            //generate bearer token if your endpoint requires authorization
            var token = TokenGenerator.GenerateAccessToken(UserRoleType.User.ToString(), userId);

            var client = HttpClient;
            if (!client.DefaultRequestHeaders.Contains("Authorization"))
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            // Act
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/todos", request);
            var result = await response.Content.ReadFromJsonAsync<Result<Guid>>();

            // Assert
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            result!.IsSuccess.ShouldBeTrue();
            result.Value.ShouldNotBe(Guid.Empty);
        }


        public async Task<Result<string>> CreateUser()
        {
            var user = new UserDto
            {
                FirstName = TestUserConstants.FirstName,
                LastName = TestUserConstants.LastName,
                Email = TestUserConstants.Email,
                Password = TestUserConstants.Password,
                Role = UserRoleType.User

            };

            HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/api/user", user);
            var result = await response.Content.ReadFromJsonAsync<Result<string>>();
            return result!;
        }
    }
}
