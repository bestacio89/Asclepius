// Application/Members/Commands/DeleteMemberCommandHandler.cs
using Franz.Common.Business.Repositories;
using Franz.Common.Mediator.Errors;
using Franz.Common.Mediator.Handlers;
using Franz.Common.Mediator.Results;
using Asclepius.Contracts.Commands.Members;
using Asclepius.Domain.Entities;

namespace Asclepius.Application.Members.Commands;

public sealed class DeleteMemberCommandHandler
    : ICommandHandler<DeleteMemberCommand, Result>
{
    private readonly IEntityRepository<Member, int> _memberRepository;

    public DeleteMemberCommandHandler(IEntityRepository<Member, int> memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<Result> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
            return Error.NotFound("Member", request.MemberId).ToFailure<Result>();

        await _memberRepository.DeleteAsync(member);
        
        return Result.Success();
    }
}
