using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Mapping;
using HomeLibrary.Application.Services.ContentsFormatterServices;
using HomeLibrary.Domain.Repository;
using MediatR;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Commands.Book.CreateBook
{
    public sealed class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, OperationResult<int>>
    {
        private readonly IBookRepository _repo;
        private readonly IContentsFormatterService _contents;

        public CreateBookCommandHandler(IBookRepository repo, IContentsFormatterService contents)
        {
            _repo = repo;
            _contents = contents;
        }

        public async Task<OperationResult<int>> Handle(CreateBookCommand req, CancellationToken ct)
        {
            var xml = _contents.NormalizeToContentsXml(req.Book.ContentsHtml);

            var entity = req.Book.ToEntity(xml);

            var id = await _repo.InsertAsync(entity);

            return OperationResult<int>.Ok(id);
        }
    }
}
