// Application/Members/Commands/AddMemberCommandHandler.cs

using Asclepius.Domain.Entities;
using Asclepius.Domain.ValueObjects;

using IFranzMapper.Mapping.Abstractions;
using IFranzMapper.Mediator.Handlers;
using IFranzMapper.Mediator.Results;
using IFranzMapper.EntityFramework.Repositories;
using Asclepius.Persistence;
using Asclepius.Contracts.Commands.Members;

namespace Asclepius.Application.Members.Commands.Handlers;

public sealed class AddMemberCommandHandler
    : ICommandHandler<AddMemberCommand, Result<int>>
{
    private readonly EntityRepository<ApplicationDbContext,Member, int> _memberRepository;
    private readonly IFranzMapper _mapper;

    public AddMemberCommandHandler(EntityRepository<ApplicationDbContext, Member, int> memberRepository, IFranzMapper mapper)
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
