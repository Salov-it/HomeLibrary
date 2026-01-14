using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Dtos.Book;
using HomeLibrary.Application.Mapping;
using HomeLibrary.Domain.Repository;
using MediatR;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Queries.Book.SearchByChapter
{
    public sealed class SearchBookByChapterQueryHandler : IRequestHandler<SearchBookByChapterQuery, OperationResult<IReadOnlyList<BookViewDto>>>
    {
        private readonly IBookRepository _repo;

        public SearchBookByChapterQueryHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<OperationResult<IReadOnlyList<BookViewDto>>> Handle(SearchBookByChapterQuery request,CancellationToken ct)
        {

            if (string.IsNullOrWhiteSpace(request.Query))
                return OperationResult<IReadOnlyList<BookViewDto>>
                    .Ok(Array.Empty<BookViewDto>());

            var books = await _repo.SearchByChapterAsync(request.Query);

            var dtos = books
                .Select(b => b.ToViewDto())
                .ToList()
                .AsReadOnly();

            return OperationResult<IReadOnlyList<BookViewDto>>.Ok(dtos);
        }

    }

}
