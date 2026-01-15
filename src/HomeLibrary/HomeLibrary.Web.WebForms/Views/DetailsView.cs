using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HomeLibrary.Web.WebForms.Views
{
    public sealed partial class DetailsView : UserControl
    {
        public event Action? Back;
        public event Action<int>? Edit;

        private int _id;

        public DetailsView()
        {
            InitializeComponent();
        }

        public void Bind(BookViewModel? vm)
        {
            lblTitle.Text = vm.Title;
            lblAuthor.Text = "Author: " + vm.Author;
            lblYear.Text = "Year: " + vm.PublishYear;
            lblIsbn.Text = "ISBN: " + vm.ISBN;
            _id = vm.Id;

            chaptersList.Items.Clear();

            if (!string.IsNullOrWhiteSpace(vm.ContentsXml))
            {
                var doc = XDocument.Parse(vm.ContentsXml);
                foreach (var ch in doc.Root!.Elements("chapter"))
                    chaptersList.Items.Add(ch.Attribute("title")?.Value);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Back?.Invoke();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Edit?.Invoke(_id);
        }
    }
}
