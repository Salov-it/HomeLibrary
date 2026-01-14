using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.Dtos.Book
{
    public sealed class UpdateBookDto
    {
        public int Id { get; set; }
        public string RowVer { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int PublishYear { get; set; }
        public string? ISBN { get; set; }
        public string ContentsHtml { get; set; } = "";
    }
}
