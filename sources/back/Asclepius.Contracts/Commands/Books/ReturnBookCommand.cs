using Franz.Common.Mediator.Messages;
using Franz.Common.Mediator.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asclepius.Contracts.Commands.Books
{
    public sealed record ReturnBookCommand(int MemberId, int BookId) : ICommand<Result>;

 
}
