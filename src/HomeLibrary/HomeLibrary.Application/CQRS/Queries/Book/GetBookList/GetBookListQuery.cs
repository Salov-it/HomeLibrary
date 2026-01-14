using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Dtos.Book;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Queries.Book.GetBookList
{
    public sealed record GetBookListQuery() : IRequest<OperationResult<IReadOnlyList<BookViewDto>>>;

}
