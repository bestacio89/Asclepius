// Application/Members/Queries/GetMemberByIdQueryHandler.cs


using IFranzMapper.Business.Domain;
using IFranzMapper.EntityFramework.Repositories;
using IFranzMapper.Mapping.Abstractions;
using IFranzMapper.Mediator.Errors;
using IFranzMapper.Mediator.Handlers;
using IFranzMapper.Mediator.Results;
using Asclepius.Contracts.DTOs;
using Asclepius.Contracts.Queries.Members;
using Asclepius.Domain.Entities;
using Asclepius.Persistence;

namespace Asclepius.Application.Members.Queries;

public sealed class GetMemberByIdQueryHandler
    : IQueryHandler<GetMemberByIdQuery, Result<MemberDto>>
{
    private readonly EntityRepository<ApplicationDbContext, Member, int> _memberRepository;
    private readonly IFranzMapper _mapper;

    public GetMemberByIdQueryHandler(EntityRepository<ApplicationDbContext, Member, int>  memberRepository, IFranzMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<Result<MemberDto>> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(request.MemberId);
        if (member is null)
            return Error.NotFound("Member", request.MemberId).ToFailure<MemberDto>();

        return _mapper.Map<Member, MemberDto>(member).ToResult();
    }
}
