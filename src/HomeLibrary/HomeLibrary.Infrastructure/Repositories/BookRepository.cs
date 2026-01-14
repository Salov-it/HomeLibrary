using Dapper;
using HomeLibrary.Domain.Entities;
using HomeLibrary.Domain.Repository;
using HomeLibrary.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HomeLibrary.Infrastructure.Repositories
{
    public sealed class BookRepository : IBookRepository
    {
        private readonly IConnectionStringProvider _cs;

        public BookRepository(IConnectionStringProvider cs)
        {
            _cs = cs;
        }

        public async Task<int> InsertAsync(Book book)
        {
            using var con = new SqlConnection(_cs.GetConnectionString());
            return await con.ExecuteScalarAsync<int>("Book_Insert", new
            {
                book.Title,
                book.Author,
                book.PublishYear,
                book.ISBN,
                book.ContentsXml
            }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(Book book)
        {
            using var con = new SqlConnection(_cs.GetConnectionString());

            var newRowVer = await con.ExecuteScalarAsync<byte[]>(
                "Book_Update",
                new
                {
                    book.Id,
                    book.RowVer,
                    book.Title,
                    book.Author,
                    book.PublishYear,
                    book.ISBN,
                    book.ContentsXml
                },
                commandType: CommandType.StoredProcedure);

            book.RowVer = newRowVer;
        }


        public async Task DeleteAsync(int id)
        {
            using var con = new SqlConnection(_cs.GetConnectionString());
            await con.ExecuteAsync("Book_Delete", new { Id = id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            using var con = new SqlConnection(_cs.GetConnectionString());
            return await con.QuerySingleOrDefaultAsync<Book>("Book_GetById", new { Id = id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IReadOnlyList<Book>> GetListAsync()
        {
            using var con = new SqlConnection(_cs.GetConnectionString());
            var list = await con.QueryAsync<Book>("Book_GetList", commandType: System.Data.CommandType.StoredProcedure);
            return list.ToList();
        }

        public async Task<IReadOnlyList<Book>> SearchByChapterAsync(string query)
        {
            using var con = new SqlConnection(_cs.GetConnectionString());

            var list = await con.QueryAsync<Book>(
                "Book_SearchByChapter",
                new { query },
                commandType: CommandType.StoredProcedure);

            return list.ToList();
        }

    }
}
