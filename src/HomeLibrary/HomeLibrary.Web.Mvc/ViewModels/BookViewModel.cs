using System.ComponentModel.DataAnnotations;

namespace HomeLibrary.Web.Mvc.ViewModels
{
    public sealed class BookViewModel
    {
        public int Id { get; set; }

        public string RowVer { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int PublishYear { get; set; }
        public string ISBN { get; set; } = null!;
        public string ContentsHtml { get; set; } = "";
        public string ContentsXml { get; set; }
    }

}
