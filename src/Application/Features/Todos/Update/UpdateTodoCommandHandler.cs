using Application.Abstractions.Data;
using AutoMapper;
using Domain.Todos;
using MediatR;
using Shared;

namespace Application.Features.Todos.Update
{
    public class UpdateTodoCommand : IRequest<Result<TodoDto>>
    {
        public Guid TodoItemId { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;

    }
    internal sealed class UpdateTodoCommandHandler(ITodoRepository todoRepository,
        IMapper mapper
        ) : IRequestHandler<UpdateTodoCommand, Result<TodoDto>>
    {

        public async Task<Result<TodoDto>> Handle(UpdateTodoCommand command, CancellationToken cancellationToken)
        {
            var todo = await todoRepository.GetByIdAsync(command.TodoItemId, CancellationToken.None);

            if (todo is null)
            {
                return Result.Failure<TodoDto>(TodoItemErrors.NotFound(command.TodoItemId));
            }

            todo.Title = command.Title;
            todo.IsCompleted = command.IsCompleted;
            var updatedTodo = await todoRepository.UpdateAsync(todo, CancellationToken.None);
            return mapper.Map<TodoDto>(updatedTodo);

        }

    }
}