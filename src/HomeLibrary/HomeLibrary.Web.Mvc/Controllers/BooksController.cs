using HomeLibrary.Application.CQRS.Commands.Book.CreateBook;
using HomeLibrary.Application.CQRS.Commands.Book.DeleteBook;
using HomeLibrary.Application.CQRS.Commands.Book.UpdateBook;
using HomeLibrary.Application.CQRS.Queries.Book.GetBookById;
using HomeLibrary.Application.CQRS.Queries.Book.GetBookList;
using HomeLibrary.Application.CQRS.Queries.Book.SearchByChapter;
using HomeLibrary.Web.Mvc.Mappers;
using HomeLibrary.Web.Mvc.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HomeLibrary.Web.Mvc.Controllers
{
    public sealed class BooksController : Controller
    {
        private readonly IMediator _mediator;

        public BooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _mediator.Send(new GetBookListQuery());

            return View(result.Data!.ToViewModels());
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _mediator.Send(new GetBookByIdQuery(id));

            return View(result.Data!.ToViewModels());
        }

        public IActionResult Create()
            => View(new BookViewModel());

        [HttpPost]
        public async Task<IActionResult> Create(BookViewModel model)
        {
            var result = await _mediator.Send(new CreateBookCommand(model.ToCreateDto()));

            return View(model);
        }

 
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _mediator.Send(new GetBookByIdQuery(id));
           
            return View(result.Data!.ToViewModels());
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BookViewModel model)
        {
            
            var result = await _mediator.Send(new UpdateBookCommand(model.ToUpdateDto()));

            return View(model);
        }

    
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteBookCommand(id));
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SearchByChapter(string? q)
        {
            var result = await _mediator.Send(new SearchBookByChapterQuery(q));

            return View(result.Data!.ToViewModels());
        }

    }
}