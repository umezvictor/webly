using Domain.Users;
using System.ComponentModel.DataAnnotations;

namespace Domain.Todos
{
    public sealed class TodoItem
    {
        public TodoItem()
        {
            TodoItemId = Guid.NewGuid();
        }

        [Key]
        public Guid TodoItemId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsCompleted { get; set; } = false;

        public string UserId { get; set; } = string.Empty;

        public User? User { get; set; }
    }

}
