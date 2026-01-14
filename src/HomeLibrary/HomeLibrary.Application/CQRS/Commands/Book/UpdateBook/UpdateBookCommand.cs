using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Dtos.Book;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Commands.Book.UpdateBook
{
    public sealed record UpdateBookCommand(UpdateBookDto Book) : IRequest<OperationResult<Unit>>;

}
