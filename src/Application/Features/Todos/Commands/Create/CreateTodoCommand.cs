using MediatR;
using Shared;

namespace Application.Features.Todos.Commands.Create
{
    public class CreateTodoCommand : IRequest<Result<Guid>>
    {
        public string Title { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonIgnore]
        public Guid UserId { get; set; }

    }
}
