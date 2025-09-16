using AutoMapper;
using Todo.Application.DTOs.TodoDtos;
using Todo.Domain.Models;

namespace Todo.Application
{
    public class TodoMappingProfile : Profile
    {
        public TodoMappingProfile()
        {
            CreateMap<ToDoItem, ToDoItemDto>();
            CreateMap<CreateToDoDto, ToDoItem>();
            CreateMap<SearchToDoDto, ToDoItemDto>();
        }
    }
}