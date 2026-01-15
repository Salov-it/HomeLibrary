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
    public sealed partial class CreateView : UserControl
    {
        public event Func<BookViewModel, System.Threading.Tasks.Task>? Save;
        public event Action? Back;

        public CreateView()
        {
            InitializeComponent();
        }

        public void BindEmpty()
        {
            txtTitle.Text = "";
            txtAuthor.Text = "";
            numYear.Value = DateTime.Now.Year;
            txtIsbn.Text = "";
            txtContents.Text = "";
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            var vm = new BookViewModel
            {
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                PublishYear = (int)numYear.Value,
                ISBN = txtIsbn.Text.Trim(),
                ContentsHtml = ContentsFormatter.ToHtml(txtContents.Text)
            };

            if (Save != null)
                await Save(vm);
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Back?.Invoke();
        }
    }
}
