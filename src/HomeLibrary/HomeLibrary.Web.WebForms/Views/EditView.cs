using HomeLibrary.Web.WebForms.Formatting;
using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HomeLibrary.Web.WebForms.Views
{
    public sealed partial class EditView : UserControl
    {
        public event Action? Back;
        public event Action<BookViewModel>? Save;

        public EditView()
        {
            InitializeComponent();
        }

        public void Bind(BookViewModel vm)
        {
            
            Tag = vm;

            txtTitle.Text = vm.Title;
            txtAuthor.Text = vm.Author;
            numYear.Value = vm.PublishYear;
            txtIsbn.Text = vm.ISBN;

            txtContents.Text = vm.ContentsHtml;

           
            txtContents.Text = ContentsFormatter.ToPlainText(vm.ContentsHtml);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var source = (BookViewModel)Tag!;

            
            var updated = new BookViewModel();
            updated.Id = source.Id;
            updated.RowVer = source.RowVer;

            updated.Title = txtTitle.Text;
            updated.Author = txtAuthor.Text;
            updated.PublishYear = (int)numYear.Value;
            updated.ISBN = txtIsbn.Text;

            
            updated.ContentsHtml = ContentsFormatter.ToHtml(txtContents.Text);

            Save?.Invoke(updated);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Back?.Invoke();
        }
    }
}