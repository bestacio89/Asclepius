using Asclepius.Application.Books.Commands;
using Franz.Common.EntityFramework.Repositories;
using Franz.Common.Mediator.Errors;
using Franz.Common.Mediator.Handlers;
using Franz.Common.Mediator.Results;
using Asclepius.Contracts.Commands.Books;
using Asclepius.Domain.Entities;
using Asclepius.Persistence;


public sealed class ReturnBookCommandHandler : ICommandHandler<ReturnBookCommand, Result>
{
    private readonly EntityRepository<ApplicationDbContext, Book, int> _bookRepository;
    private readonly EntityRepository<ApplicationDbContext, Member, int> _memberRepository;

    public ReturnBookCommandHandler(EntityRepository<ApplicationDbContext, Book, int> bookRepository, EntityRepository<ApplicationDbContext, Member, int> memberRepository)
    {
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
    }

    public async Task<Result> Handle(ReturnBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);
        if (book is null)
            return Result.Failure(Error.NotFound("Book", request.BookId));

        var member = await _memberRepository.GetByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
            return Result.Failure(Error.NotFound("Member", request.MemberId));

        var returnResult = member.ReturnBook(book);
        if (returnResult.IsSuccess)
            return returnResult;

        await _bookRepository.UpdateAsync(book, cancellationToken);
        await _memberRepository.UpdateAsync(member, cancellationToken);

        return Result.Success();
    }
}
