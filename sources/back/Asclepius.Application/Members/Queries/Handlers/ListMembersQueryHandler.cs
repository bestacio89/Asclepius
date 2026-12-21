

using IFranzMapper.Business.Domain;
using IFranzMapper.Mapping.Abstractions;
using IFranzMapper.Mediator.Handlers;
using IFranzMapper.Mediator.Results;
using Asclepius.Contracts.DTOs;
using Asclepius.Domain.Entities;

using Asclepius.Contracts.Queries.Members;
using Asclepius.Persistence;
using IFranzMapper.EntityFramework.Repositories;

namespace Asclepius.Application.Members.Queries;

public sealed class ListMembersQueryHandler
    : IQueryHandler<ListMembersQuery, Result<IReadOnlyCollection<MemberDto>>>
{
    private readonly EntityRepository<ApplicationDbContext, Member, int> _memberRepository;
    private readonly IFranzMapper _mapper;

    public ListMembersQueryHandler(EntityRepository<ApplicationDbContext, Member, int> memberRepository, IFranzMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyCollection<MemberDto>>> Handle(ListMembersQuery request, CancellationToken cancellationToken)
    {
        var members = await _memberRepository.GetAllAsync(cancellationToken);
        var mapped = _mapper.Map<IReadOnlyCollection<Member>,IReadOnlyCollection<MemberDto>>((IReadOnlyCollection<Member>)members);

        return mapped.ToResult();
    }
}
