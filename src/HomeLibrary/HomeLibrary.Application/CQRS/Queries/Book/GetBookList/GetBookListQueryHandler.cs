using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Dtos.Book;
using HomeLibrary.Application.Mapping;
using HomeLibrary.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Queries.Book.GetBookList
{
    public sealed class GetBookListQueryHandler : IRequestHandler<GetBookListQuery, OperationResult<IReadOnlyList<BookViewDto>>>
    {
        private readonly IBookRepository _repo;

        public GetBookListQueryHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<OperationResult<IReadOnlyList<BookViewDto>>> Handle(GetBookListQuery req, CancellationToken ct)
        {
            var list = await _repo.GetListAsync();
            return OperationResult<IReadOnlyList<BookViewDto>>.Ok(list.Select(b => b.ToViewDto()).ToList());
        }
    }
}
