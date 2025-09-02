using Application.Abstractions.Data;
using AutoMapper;
using Domain.Todos;
using MediatR;
using Shared;

namespace Application.Features.Todos.Queries
{
    public class GetTodoQuery : IRequest<Result<TodoDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetTodoQueryHandler(ITodoRepository todoRepository,
        IMapper mapper) : IRequestHandler<GetTodoQuery, Result<TodoDto>>
    {
        public async Task<Result<TodoDto>> Handle(GetTodoQuery query, CancellationToken cancellationToken)
        {
            var todo = await todoRepository.GetByIdAsync(query.Id, CancellationToken.None);

            if (todo == null)
                return Result.Failure<TodoDto>(TodoItemErrors.NotFound(query.Id));
            return mapper.Map<TodoDto>(todo);
        }
    }
}
//vytenio g. 18, Vilnius
