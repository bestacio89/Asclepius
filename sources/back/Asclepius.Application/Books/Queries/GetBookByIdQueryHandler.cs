

// Queries/Books/Handlers/GetBookByIdQueryHandler.cs
using Franz.Common.Mediator.Errors;
using Franz.Common.Mediator.Handlers;
using Franz.Common.Mediator.Results;
using Franz.Common.Mapping.Abstractions;
using Asclepius.Domain.Entities;
using Asclepius.Contracts.DTOs;
using Asclepius.Contracts.Queries.Books;
using Franz.Common.Business.Repositories;

namespace Asclepius.Application.Books.Queries
{
    public sealed class GetBookByIdQueryHandler
    : IQueryHandler<GetBookByIdQuery, Result<BookDto>>
    {
        private readonly IEntityRepository<Book, int> _bookRepository;
    private readonly IFranzMapper _mapper;

        public GetBookByIdQueryHandler(IEntityRepository<Book, int> bookRepository, IFranzMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        public async Task<Result<BookDto>> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.BookId);

            if (book is null)
                return "Book not found".ToFailure<BookDto>();

            return _mapper.Map<Book,BookDto>(book).ToResult();
        }
    }

}
