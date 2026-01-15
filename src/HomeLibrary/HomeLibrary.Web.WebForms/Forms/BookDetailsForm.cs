using HomeLibrary.Web.WebForms.Controllers;
using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Forms
{
    public sealed partial class BookDetailsForm : Form
    {
        private readonly BooksWinFormsController _controller;
        private readonly int _bookId;

        public BookDetailsForm(int id, BooksWinFormsController controller)
        {
            _bookId = id;
            _controller = controller;
            InitializeComponent();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var vm = await _controller.Details(_bookId);
            Bind(vm);
        }

        private void Bind(BookViewModel vm)
        {
            lblTitle.Text = vm.Title;
            lblAuthor.Text = "Author: " + vm.Author;
            lblYear.Text = "Year: " + vm.PublishYear;
            lblIsbn.Text = "ISBN: " + vm.ISBN;

            listChapters.Items.Clear();

            if (!string.IsNullOrWhiteSpace(vm.ContentsXml))
            {
                var doc = System.Xml.Linq.XDocument.Parse(vm.ContentsXml);
                foreach (var ch in doc.Root!.Elements("chapter"))
                    listChapters.Items.Add(ch.Attribute("title")?.Value);
            }
            else
            {
                listChapters.Items.Add("No contents");
            }
        }
    }
}
