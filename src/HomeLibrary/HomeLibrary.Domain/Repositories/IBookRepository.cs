using HomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Domain.Repository
{
    public interface IBookRepository
    {
        Task<int> InsertAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);
        Task<Book?> GetByIdAsync(int id);
        Task<IReadOnlyList<Book>> GetListAsync();
        Task<IReadOnlyList<Book>> SearchByChapterAsync(string chapterTitle);
    }
}
