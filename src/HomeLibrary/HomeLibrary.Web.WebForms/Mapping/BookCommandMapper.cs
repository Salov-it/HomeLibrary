using HomeLibrary.Application.Dtos.Book;
using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Mapping
{
    public static class BookCommandMapper
    {
        public static CreateBookDto ToCreateDto(this BookViewModel vm)
        {
            return new CreateBookDto
            {
                Title = vm.Title,
                Author = vm.Author,
                PublishYear = vm.PublishYear,
                ISBN = vm.ISBN,
                ContentsHtml = vm.ContentsHtml

            };
        }

        public static UpdateBookDto ToUpdateDto(this BookViewModel vm)
        {
            return new UpdateBookDto
            {
                Id = vm.Id,
                Title = vm.Title,
                RowVer = vm.RowVer,
                Author = vm.Author,
                PublishYear = vm.PublishYear,
                ISBN = vm.ISBN,
                ContentsHtml = vm.ContentsHtml
            };
        }
    }
}
