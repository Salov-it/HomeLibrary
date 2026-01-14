using HomeLibrary.Application.Dtos.Book;
using HomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.Mapping
{
    public static class BookMapping
    {
        
        public static Book ToEntity(this CreateBookDto dto, string normalizedXml)
            => new()
            {
                Title = dto.Title,
                Author = dto.Author,
                PublishYear = dto.PublishYear,
                ISBN = dto.ISBN,
                ContentsXml = normalizedXml
            };

     
        public static Book ToEntity(this UpdateBookDto dto, string normalizedXml)
            => new()
            {
                Id = dto.Id,
                Title = dto.Title,
                Author = dto.Author,
                PublishYear = dto.PublishYear,
                ISBN = dto.ISBN,
                ContentsXml = normalizedXml
            };

        public static BookViewDto ToViewDto(this Book entity)
            => new()
            {
                Id = entity.Id,
                Title = entity.Title,
                Author = entity.Author,
                PublishYear = entity.PublishYear,
                ISBN = entity.ISBN,
                ContentsXml = entity.ContentsXml
            };
    }
}