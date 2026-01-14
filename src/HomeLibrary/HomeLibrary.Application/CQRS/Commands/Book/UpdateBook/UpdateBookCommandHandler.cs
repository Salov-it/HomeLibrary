using HomeLibrary.Application.Dtos;
using HomeLibrary.Application.Mapping;
using HomeLibrary.Application.Services.ContentsFormatterServices;
using HomeLibrary.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Commands.Book.UpdateBook
{
    public sealed class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, OperationResult<Unit>>
    {
        private readonly IBookRepository _repo;
        private readonly IContentsFormatterService _contents;

        public UpdateBookCommandHandler(IBookRepository repo, IContentsFormatterService contents)
        {
            _repo = repo;
            _contents = contents;
        }

        public async Task<OperationResult<Unit>> Handle(UpdateBookCommand req, CancellationToken ct)
        {
            var xml = _contents.NormalizeToContentsXml(req.Book.ContentsHtml);

            var entity = req.Book.ToEntity(xml);
            entity.RowVer = Convert.FromBase64String(req.Book.RowVer);


            await _repo.UpdateAsync(entity);

            return OperationResult<Unit>.Ok(Unit.Value);
        }

    }
}
