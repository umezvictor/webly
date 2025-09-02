using AutoMapper;
using Domain.Todos;
using Shared;

namespace Application.Mappings
{

    public class TodoProfile : Profile
    {
        public TodoProfile()
        {
            CreateMap<TodoItem, TodoDto>();
            CreateMap<TodoDto, TodoItem>();
        }
    }
}
