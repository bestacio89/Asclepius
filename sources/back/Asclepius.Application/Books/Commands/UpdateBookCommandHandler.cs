// Commands/Books/Handlers/UpdateBookCommandHandler.cs
using Franz.Common.EntityFramework.Repositories;
using Franz.Common.Mediator.Errors;
using Franz.Common.Mediator.Handlers;
using Franz.Common.Mediator.Results;
using Asclepius.Contracts.Commands.Books;
using Asclepius.Domain.Entities;
using Asclepius.Domain.ValueObjects;
using Asclepius.Persistence;

namespace Asclepius.Application.Books.Commands
{
    public sealed class UpdateBookCommandHandler : ICommandHandler<UpdateBookCommand, Result>
    {
        private readonly EntityRepository<ApplicationDbContext, Book, int> _bookRepository;

        public UpdateBookCommandHandler(EntityRepository<ApplicationDbContext, Book, int> bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Result> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken);
            if (book is null)
                return Error.NotFound("Book", request.Id).ToFailure<Result>();

            book.UpdateDetails(
                new Title(request.Title),
                new Author(request.Author),
                new ISBN(request.Isbn),
                request.Copies
            );

            await _bookRepository.UpdateAsync(book, cancellationToken);
          

            return Result.Success();
        }
    }
}
