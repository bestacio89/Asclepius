// Application/Members/Queries/GetMemberByIdQuery.cs
using Franz.Common.Mediator.Messages;
using Franz.Common.Mediator.Results;
using Asclepius.Contracts.DTOs;

namespace Asclepius.Contracts.Queries.Members;

public sealed record GetMemberByIdQuery(int MemberId)
    : IQuery<Result<MemberDto>>;
