using FluentValidation;

namespace Application.Features.Todos.Commands.Create
{
    public class CreateTodoCommandValidator : AbstractValidator<CreateTodoCommand>
    {
        public CreateTodoCommandValidator()
        {

            RuleFor(p => p.Title)
            .NotEmpty()
            .NotNull()
            .WithMessage("You must enter a title");
        }

    }
}
