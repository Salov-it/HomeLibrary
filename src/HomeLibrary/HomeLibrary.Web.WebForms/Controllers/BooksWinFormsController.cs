using HomeLibrary.Application.CQRS.Commands.Book.CreateBook;
using HomeLibrary.Application.CQRS.Commands.Book.DeleteBook;
using HomeLibrary.Application.CQRS.Commands.Book.UpdateBook;
using HomeLibrary.Application.CQRS.Queries.Book.GetBookById;
using HomeLibrary.Application.CQRS.Queries.Book.GetBookList;
using HomeLibrary.Application.CQRS.Queries.Book.SearchByChapter;
using HomeLibrary.Web.WebForms.Mapping;
using HomeLibrary.Web.WebForms.ViewModels;
using MediatR;

namespace HomeLibrary.Web.WebForms.Controllers
{
    public sealed class BooksWinFormsController
    {
        private readonly IMediator _mediator;

        public BooksWinFormsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IReadOnlyList<BookViewModel>> Index()
        {
            var result = await _mediator.Send(new GetBookListQuery());

            var list = new List<BookViewModel>();
            foreach (var dto in result.Data!)
            {
                list.Add(dto.ToViewModels());
            }

            return list;
        }

        public async Task<BookViewModel?> Details(int id)
        {
            var result = await _mediator.Send(new GetBookByIdQuery(id));
            if (result.Data == null)
                return null;

            return result.Data.ToViewModels();
        }

        public BookViewModel Create()
        {
            return new BookViewModel();
        }

        public async Task Create(BookViewModel model)
        {
            await _mediator.Send(new CreateBookCommand(model.ToCreateDto()));
        }

        public async Task<BookViewModel?> Edit(int id)
        {
            var result = await _mediator.Send(new GetBookByIdQuery(id));
            if (result.Data == null)
                return null;

            return result.Data.ToViewModels();
        }

        public async Task Edit(BookViewModel model)
        {
            await _mediator.Send(new UpdateBookCommand(model.ToUpdateDto()));
        }

        public async Task Delete(int id)
        {
            await _mediator.Send(new DeleteBookCommand(id));
        }

        public async Task<IReadOnlyList<BookViewModel>> SearchByChapter(string? q)
        {
            var result = await _mediator.Send(new SearchBookByChapterQuery(q));

            var list = new List<BookViewModel>();
            foreach (var dto in result.Data!)
            {
                list.Add(dto.ToViewModels());
            }

            return list;
        }
    }
}
