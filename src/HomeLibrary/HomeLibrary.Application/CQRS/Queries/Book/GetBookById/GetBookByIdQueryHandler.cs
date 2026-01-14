using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Dtos.Book;
using HomeLibrary.Application.Mapping;
using HomeLibrary.Application.Services.ContentsFormatterServices;
using HomeLibrary.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Queries.Book.GetBookById
{
    public sealed class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, OperationResult<BookViewDto?>>
    {
        private readonly IBookRepository _repo;
        private readonly IContentsFormatterService _contents;

        public GetBookByIdQueryHandler(IBookRepository repo, IContentsFormatterService contents)
        {
            _repo = repo;
            _contents = contents;
        }

        public async Task<OperationResult<BookViewDto?>> Handle(GetBookByIdQuery req, CancellationToken ct)
        {
            var book = await _repo.GetByIdAsync(req.Id);

            if (book == null)
                return OperationResult<BookViewDto?>.Ok(null);

            var dto = book.ToViewDto();

            dto.ContentsHtml = _contents.ConvertXmlToEditableHtml(dto.ContentsXml);
            dto.RowVer = Convert.ToBase64String(book.RowVer);

            return OperationResult<BookViewDto?>.Ok(dto);
        }
    }
}
