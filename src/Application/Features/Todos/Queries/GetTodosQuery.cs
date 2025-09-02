using MediatR;
using Shared;

namespace Application.Features.Todos.Queries
{
    public class GetTodosQuery : IRequest<Result<List<TodoDto>>>
    {
        public Guid UserId { get; set; }
    }
}
