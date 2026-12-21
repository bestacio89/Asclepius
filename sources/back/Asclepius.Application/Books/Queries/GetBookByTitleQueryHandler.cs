


using Asclepius.Domain.Entities;

using IFranzMapper.Mapping.Abstractions;
using IFranzMapper.Mediator.Handlers;
using IFranzMapper.Mediator.Results;
using Asclepius.Contracts.DTOs;
using Asclepius.Contracts.Persistence;
using Asclepius.Contracts.Queries.Books;

namespace Asclepius.Application.Books.Queries;
public sealed class GetBookByTitleQueryHandler
    : IQueryHandler<GetBookByTitleQuery, Result<IEnumerable<BookDto>>>
{
    private readonly IBookRepository _bookRepository;
    private readonly IFranzMapper _mapper;

    public GetBookByTitleQueryHandler(IBookRepository bookRepository, IFranzMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<BookDto>>> Handle(
        GetBookByTitleQuery request,
        CancellationToken cancellationToken)
    {
        var books = await _bookRepository.GetBooksByAuthorAsync(request.Title, cancellationToken);

        if (books is null || !books.Any())
            return "No books found with the given title".ToFailure<IEnumerable<BookDto>>();

        return _mapper.Map<IEnumerable<Book>,IEnumerable<BookDto>>(books).ToResult();
    }
}
