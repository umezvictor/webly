using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Services;
using Application.Features.Todos.Commands.Create;
using Domain.Todos;
using Domain.Users;
using Moq;
using Shared;
using Shared.Enums;
using Shouldly;

namespace TestSuite.UnitTests
{
    public class TodoTests
    {
        private readonly Mock<ITodoRepository> _todoMock = new();
        private readonly Mock<IUserService> _userServiceMock = new();
        private readonly Mock<IUserContext> _userContextMock = new();
        private readonly CreateTodoCommandHandler _serviceToTest;

        public TodoTests()
        {
            _serviceToTest = new CreateTodoCommandHandler(_todoMock.Object, _userServiceMock.Object,
                _userContextMock.Object);
        }

        /// <summary>
        /// naming convention: method-under-test/state-under-test/expected-behavior
        /// </summary>
        /// <returns></returns>

        [Fact]
        public async Task Handle_WhenGivenValidCreateTodoCommand_ShouldReturnSuccessfulResult()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var cancellationToken = CancellationToken.None;
            var createTodoCommand = new CreateTodoCommand { Title = "Do something", UserId = userId };

            var user = new User { FirstName = "victor", LastName = "umezuruike", Email = "vic@gmail.com" };

            _userContextMock.Setup(x => x.UserId).Returns(userId);
            _userServiceMock.Setup(x => x.FindUserByIdAsync(userId.ToString())).ReturnsAsync(new Result<User>(user, true, Error.None));
            _todoMock.Setup(x => x.CreateAsync(It.IsAny<TodoItem>(), cancellationToken)).ReturnsAsync(Guid.NewGuid());

            // Act
            var result = await _serviceToTest.Handle(createTodoCommand, cancellationToken);

            // Assert
            result.IsSuccess.ShouldBeTrue();
            result.ShouldBeOfType<Result<Guid>>();
        }


        [Fact]
        public async Task Handle_WhenUserIdDoesNotMatch_ShouldReturnFailureResult()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var cancellationToken = CancellationToken.None;
            var createTodoCommand = new CreateTodoCommand { Title = "Do something", UserId = userId };

            _userContextMock.Setup(x => x.UserId).Returns(Guid.NewGuid());

            // Act
            var result = await _serviceToTest.Handle(createTodoCommand, cancellationToken);

            var res = result.Error.Type;

            // Assert
            result.IsFailure.ShouldBeTrue();
            result.ShouldBeOfType<Result<Guid>>();
            result.Error.Type.ShouldBeEquivalentTo(ErrorType.Failure);
        }

    }

}
