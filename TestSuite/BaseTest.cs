using Application.Features.Todos.Commands.Create;
using Domain.Users;
using Infrastructure.Database;
using System.Reflection;
using Webly;

namespace TestSuite
{
    /// <summary>
    /// here you're saying, get DomainAssembly (the assembly of the Domain layer) 
    /// from the assembly where User class was created, and so on
    /// </summary>
    public abstract class BaseTest
    {
        protected static readonly Assembly DomainAssembly = typeof(User).Assembly;
        protected static readonly Assembly ApplicationAssembly = typeof(CreateTodoCommand).Assembly;
        protected static readonly Assembly InfrastructureAssembly = typeof(ApplicationDbContext).Assembly;
        protected static readonly Assembly PresentationAssembly = typeof(Program).Assembly;
    }
}
