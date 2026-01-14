using HomeLibrary.Application.Dtos.Book;
using MediatR;
using HomeLibrary.Application.Dtos;

namespace HomeLibrary.Application.CQRS.Commands.Book.CreateBook
{
    public sealed record CreateBookCommand(CreateBookDto Book): IRequest<OperationResult<int>>;

}
