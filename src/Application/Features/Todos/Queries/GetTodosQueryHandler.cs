using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using AutoMapper;
using Domain.Todos;
using Domain.Users;
using MediatR;
using Shared;

namespace Application.Features.Todos.Queries
{

    public class GetTodosQueryHandler(ITodoRepository todoRepository, IMapper mapper,
        IUserContext userContext) : IRequestHandler<GetTodosQuery, Result<List<TodoDto>>>
    {
        public async Task<Result<List<TodoDto>>> Handle(GetTodosQuery query, CancellationToken cancellationToken)
        {
            if (userContext.UserId != query.UserId)
                return Result.Failure<List<TodoDto>>(UserErrors.Unauthorized());

            var todos = await todoRepository.GetTodoItemsAsync(userContext.UserId.ToString(), CancellationToken.None);

            if (todos is null)
                return Result.Failure<List<TodoDto>>(TodoItemErrors.NoRecordsFound);

            return mapper.Map<List<TodoDto>>(todos);
        }
    }
}