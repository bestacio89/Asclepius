using IFranzMapper.Business.Domain;
using IFranzMapper.Mapping.Abstractions;
using IFranzMapper.Mediator.Handlers;
using IFranzMapper.Mediator.Results;
using Asclepius.Contracts.DTOs;
using Asclepius.Contracts.Persistence;
using Asclepius.Contracts.Queries.Books;
using Asclepius.Domain.Entities;

namespace Asclepius.Application.Books.Queries;

public sealed class ListBooksQueryHandler
    : IQueryHandler<ListBooksQuery, Result<IReadOnlyCollection<BookDto>>>
{
  private readonly IBookRepository _bookRepository;
  private readonly IFranzMapper _mapper;

    public ListBooksQueryHandler(IBookRepository bookRepository, IFranzMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyCollection<BookDto>>> Handle(ListBooksQuery request, CancellationToken cancellationToken)
    {
        var books =  await _bookRepository.GetAllAsync(cancellationToken);
        var mapped = _mapper.Map<IReadOnlyCollection<Book>, IReadOnlyCollection<BookDto>>(books);

        return mapped.ToResult();
    }
}
