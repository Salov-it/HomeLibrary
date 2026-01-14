using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Dtos.Book;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Queries.Book.SearchByChapter
{
    public sealed record SearchBookByChapterQuery(string Query) : IRequest<OperationResult<IReadOnlyList<BookViewDto>>>;

}
