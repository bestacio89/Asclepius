// Application/Members/Commands/AddMemberCommandHandler.cs

using Asclepius.Domain.Entities;
using Asclepius.Domain.ValueObjects;

using Franz.Common.Mapping.Abstractions;
using Franz.Common.Mediator.Handlers;
using Franz.Common.Mediator.Results;
using Franz.Common.Business.Repositories;
using Asclepius.Contracts.Commands.Members;

namespace Asclepius.Application.Members.Commands.Handlers;

public sealed class AddMemberCommandHandler
    : ICommandHandler<AddMemberCommand, Result<int>>
{
    private readonly IEntityRepository<Member, int> _memberRepository;
    private readonly IFranzMapper _mapper;

    public AddMemberCommandHandler(IEntityRepository<Member, int> memberRepository, IFranzMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<Result<int>> Handle(AddMemberCommand request, CancellationToken cancellationToken)
    {
        var member = new Member( new FullName (request.FullName), new Email(request.Email));

        await _memberRepository.AddAsync(member, cancellationToken);
        return member.Id.ToResult();
    }
}
