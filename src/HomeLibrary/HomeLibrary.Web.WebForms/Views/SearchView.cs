using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    public sealed partial class SearchView : UserControl
    {
        public event Action<string>? Search;
        public event Action<int>? Open;
        public event Action? Back;

        public SearchView()
        {
            InitializeComponent();
        }

        public void BindEmpty()
        {
            grid.DataSource = null;
        }

        public void BindResults(IReadOnlyList<BookViewModel> books)
        {
            grid.DataSource = books;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search?.Invoke(txtQuery.Text);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Back?.Invoke();
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name != "colOpen") return;

            var vm = (BookViewModel)grid.Rows[e.RowIndex].DataBoundItem;
            Open?.Invoke(vm.Id);
        }
    }
}
