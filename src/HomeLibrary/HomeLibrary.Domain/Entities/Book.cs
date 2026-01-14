using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Domain.Entities
{
    public sealed class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int PublishYear { get; set; }
        public string? ISBN { get; set; }
        public string ContentsXml { get; set; } = null!;

        public byte[] RowVer { get; set; } = Array.Empty<byte>();
    }
}
