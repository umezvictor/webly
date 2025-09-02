using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.Todos;
using MediatR;
using Shared;

namespace Application.Features.Todos.Queries
{
    public class GetPaginatedTodosQuery : IRequest<Result<PaginatedTodosResponse>>
    {
        public int Offset { get; set; }

    }

    public class GetPaginatedTodosQueryHandler(ITodoRepository todoRepository,
        IUserContext userContext) : IRequestHandler<GetPaginatedTodosQuery, Result<PaginatedTodosResponse>>
    {
        public async Task<Result<PaginatedTodosResponse>> Handle(GetPaginatedTodosQuery query, CancellationToken cancellationToken)
        {
            var response = new PaginatedTodosResponse();

            var tupleResult = await todoRepository.GetPaginatedTodoItemsAsync(query.Offset, userContext.UserId.ToString(), CancellationToken.None);
            //var tupleResult = await todoRepository.GetPaginatedTodoItemsAsync(query.Offset, "698a3da6-5cd6-42ad-b435-4762914c8177", CancellationToken.None);

            if (tupleResult.Items == null)
                return Result.Failure<PaginatedTodosResponse>(TodoItemErrors.NoRecordsFound);

            return new PaginatedTodosResponse { Todos = tupleResult.Items, TotalItemsInDbCount = tupleResult.TotalCount };
        }
    }
}

