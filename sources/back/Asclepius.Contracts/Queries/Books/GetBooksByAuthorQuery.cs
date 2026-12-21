using Asclepius.Contracts.DTOs;
using Franz.Common.Mediator.Messages;
using Franz.Common.Mediator.Results;

namespace Asclepius.Contracts.Queries.Books
{
    // Ensure the generic parameter matches the handler's expected response type
    public sealed record GetBooksByAuthorQuery(string Author) : IQuery<Result<IEnumerable<BookDto>>>;
}