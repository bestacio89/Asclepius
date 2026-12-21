// Application/Members/Commands/UpdateMemberCommandHandler.cs
using Franz.Common.EntityFramework.Repositories;
using Franz.Common.Mediator.Errors;
using Franz.Common.Mediator.Handlers;
using Franz.Common.Mediator.Results;
using Asclepius.Contracts.Commands.Members;
using Asclepius.Domain.Entities;
using Asclepius.Domain.ValueObjects;
using Asclepius.Persistence;


namespace Asclepius.Application.Members.Commands.Handlers;

public sealed class UpdateMemberCommandHandler
    : ICommandHandler<UpdateMemberCommand, Result>
{
    private readonly EntityRepository<ApplicationDbContext, Member, int> _memberRepository;

    public UpdateMemberCommandHandler(EntityRepository<ApplicationDbContext, Member, int> memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<Result> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
            return Error.NotFound("Member", request.MemberId).ToFailure<Result<Member>>();

        member.UpdateDetails(new FullName (request.FullName), new Email(request.Email));

        await _memberRepository.UpdateAsync(member, cancellationToken);

        return Result.Success();
    }
}
