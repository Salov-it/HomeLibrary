using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    public sealed partial class IndexView : UserControl
    {
        public event Action<int>? OpenRequested;
        public event Action<int>? DeleteRequested;
        public event Action? AddRequested;
        public event Action? SearchRequested;

        public IndexView()
        {
            InitializeComponent();
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            gridBooks.AutoGenerateColumns = false;
            gridBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            gridBooks.Columns.Clear();

            gridBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Title",
                DataPropertyName = "Title",
                Width = 360
            });

            gridBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Author",
                DataPropertyName = "Author",
                Width = 260
            });

            gridBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Year",
                DataPropertyName = "PublishYear",
                Width = 80
            });

            gridBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ISBN",
                DataPropertyName = "ISBN",
                Width = 180
            });

            gridBooks.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colOpen",
                HeaderText = "Actions",
                Text = "Open",
                UseColumnTextForButtonValue = true,
                Width = 90
            });

         
            gridBooks.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = "Actions",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 90
            });

            gridBooks.CellClick += OnCellClick;
        }

        public void Bind(IReadOnlyList<BookViewModel> list)
        {
            gridBooks.DataSource = null;
            gridBooks.DataSource = list;
        }

        private void OnCellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var vm = (BookViewModel)gridBooks.Rows[e.RowIndex].DataBoundItem;

            var col = gridBooks.Columns[e.ColumnIndex].Name;

            if (col == "colOpen")
                OpenRequested?.Invoke(vm.Id);

            if (col == "colDelete")
                DeleteRequested?.Invoke(vm.Id);
        }
    }
}