using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Services;
using Domain.Todos;
using Domain.Users;
using MediatR;
using Shared;

namespace Application.Features.Todos.Commands.Create
{
    public sealed class CreateTodoCommandHandler(ITodoRepository todoRepository, IUserService userService,
        IUserContext userContext
        ) : IRequestHandler<CreateTodoCommand, Result<Guid>>
    {

        public async Task<Result<Guid>> Handle(CreateTodoCommand command, CancellationToken cancellationToken)
        {

            if (userContext.UserId != command.UserId)
            {
                return Result.Failure<Guid>(UserErrors.Unauthorized());
            }

            var user = await userService.FindUserByIdAsync(command.UserId.ToString());

            if (user.Value is null)
            {
                return Result.Failure<Guid>(UserErrors.NotFound(command.UserId.ToString()));
            }


            Guid createdTodoId = await todoRepository.CreateAsync(new TodoItem
            {
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false,
                Title = command.Title,
                UserId = command.UserId.ToString(),
            }, cancellationToken);
            return createdTodoId;

        }

    }
}