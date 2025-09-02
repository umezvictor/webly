using Application.Abstractions.Data;
using Domain.Todos;
using MediatR;
using Shared;

namespace Application.Features.Todos.Delete
{
    public class DeleteTodoCommand : IRequest<Result<string>>
    {
        public Guid TodoItemId { get; set; }

    }
    internal sealed class DeleteTodoCommandHandler(ITodoRepository todoRepository
        ) : IRequestHandler<DeleteTodoCommand, Result<string>>
    {

        public async Task<Result<string>> Handle(DeleteTodoCommand command, CancellationToken cancellationToken)
        {
            var todo = await todoRepository.GetByIdAsync(command.TodoItemId, CancellationToken.None);

            if (todo is null)
            {
                return Result.Failure<string>(TodoItemErrors.NotFound(command.TodoItemId));
            }

            await todoRepository.DeleteAsync(todo, CancellationToken.None);
            return Result.Success("Deleted successfully");

        }

    }
}