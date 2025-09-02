using Domain.Users;
using Shared;

namespace Application.Abstractions.Services
{
    public interface IUserService
    {
        Task<Result<User>> FindUserByEmailAsync(string email);
        Task<Result<User>> FindUserByIdAsync(string id);
        Task<Result<string>> CreateUser(UserDto request);
    }
}