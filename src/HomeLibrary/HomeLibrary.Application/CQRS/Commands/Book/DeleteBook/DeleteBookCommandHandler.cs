using HomeLibrary.Application.Dtos;
using HomeLibrary.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.CQRS.Commands.Book.DeleteBook
{
    public sealed class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, OperationResult<Unit>>
    {
        private readonly IBookRepository _repo;

        public DeleteBookCommandHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteBookCommand req, CancellationToken ct)
        {
            await _repo.DeleteAsync(req.Id);
            return OperationResult<Unit>.Ok(Unit.Value);
        }
    }
}
