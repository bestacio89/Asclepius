

// Queries/Books/Handlers/GetBookByIdQueryHandler.cs
using IFranzMapper.Mediator;
using IFranzMapper.Errors;
using IFranzMapper.Mediator.Handlers;
using IFranzMapper.Mediator.Results;
using IFranzMapper.Mapping.Abstractions;
using Asclepius.Domain.Entities;
using IFranzMapper.Business.Domain;
using Asclepius.Contracts.DTOs;
using Asclepius.Contracts.Queries.Books;
using IFranzMapper.Business.Repositories;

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
