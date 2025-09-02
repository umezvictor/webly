using Domain.Todos;
using Shared;

namespace Application.Abstractions.Data
{
    public interface ITodoRepository
    {
        Task<Guid> CreateAsync(TodoItem TodoItem, CancellationToken cancellationToken);
        Task DeleteAsync(TodoItem todo, CancellationToken cancellationToken);
        Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken? cancellationToken);
        Task<(List<TodoDto>? Items, int TotalCount)> GetPaginatedTodoItemsAsync(int offset, string userId, CancellationToken cancellationToken);
        Task<List<TodoItem>> GetTodoItemsAsync(string userId, CancellationToken cancellationToken);
        Task<TodoItem> UpdateAsync(TodoItem todo, CancellationToken cancellationToken);
    }
}