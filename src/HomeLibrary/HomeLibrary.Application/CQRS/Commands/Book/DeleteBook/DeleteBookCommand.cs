using HomeLibrary.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Commands.Book.DeleteBook
{
    public sealed record DeleteBookCommand(int Id) : IRequest<OperationResult<Unit>>;
}
