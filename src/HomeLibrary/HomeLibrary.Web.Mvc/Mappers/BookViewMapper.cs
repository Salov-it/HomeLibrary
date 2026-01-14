using HomeLibrary.Application.Dtos.Book;
using HomeLibrary.Web.Mvc.ViewModels;

namespace HomeLibrary.Web.Mvc.Mappers
{
    public static class BookViewMapper
    {
        public static BookViewModel ToViewModels(this BookViewDto dto)
        {
            return new BookViewModel
            {
                Id = dto.Id,
                RowVer = dto.RowVer,
                Title = dto.Title,
                Author = dto.Author,
                PublishYear = dto.PublishYear,
                ISBN = dto.ISBN,
                ContentsHtml = dto.ContentsHtml,
                ContentsXml = dto.ContentsXml,
            };
        }


        public static IReadOnlyList<BookViewModel> ToViewModels(this IEnumerable<BookViewDto>? dtos)
        {
            if (dtos == null)
                return Array.Empty<BookViewModel>();

            return dtos
                .Select(ToViewModels)
                .ToList();
        }

    }
}
