using Application.Abstractions.Authentication;
using Application.Features.Todos.Commands.Create;
using Application.Features.Todos.Delete;
using Application.Features.Todos.Queries;
using Application.Features.Todos.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared;

namespace Webly.Controllers
{


    [Authorize]
    [EnableRateLimiting(Constants.RateLimitingPolicy)]
    public class TodosController(IUserContext userContext) : BaseController
    {

        [HttpPost]
        [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTodo([FromBody] CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var userId = userContext.UserId;
            request.UserId = userId;
            var response = await Mediator.Send(request);

            if (response.IsFailure)
                return BadRequest(response.Error);

            //return CreatedAtAction(nameof(GetTodo), new { id = response.Value }, response);
            //createdAtAction returns a url pointing to the newly created resource
            //you can find it in the response header. check tor a key called Location
            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(Result<List<TodoDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTodos()
        {
            var response = await Mediator.Send(new GetTodosQuery { UserId = userContext.UserId });
            if (response.IsFailure)
                return NotFound(response.Error);

            return Ok(response);
        }


        [HttpGet("paginated/{offset}")]
        [ProducesResponseType(typeof(Result<PaginatedTodosResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTodosAsync(int offset)
        {
            var response = await Mediator.Send(new GetPaginatedTodosQuery { Offset = offset });
            if (response.IsFailure)
                return NotFound(response.Error);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Result<TodoDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTodo(Guid id)
        {
            var response = await Mediator.Send(new GetTodoQuery { Id = id });
            if (response.IsFailure)
                return NotFound(response.Error);

            return Ok(response);
        }



        [HttpPut]
        [ProducesResponseType(typeof(Result<TodoDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTodo([FromBody] UpdateTodoCommand request)
        {
            var response = await Mediator.Send(request);
            if (response.IsFailure)
                return BadRequest(response.Error);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteTodo(Guid id)
        {
            var response = await Mediator.Send(new DeleteTodoCommand { TodoItemId = id });
            if (response.IsFailure)
                return BadRequest(response.Error);
            return Ok(response);
        }
    }
}









