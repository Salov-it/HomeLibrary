using HomeLibrary.Web.WebForms.UI;
using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    partial class SearchView
    {
        private TextBox txtQuery;
        private Button btnSearch;
        private DataGridView grid;
        private Button btnBack;

        private void InitializeComponent()
        {
            SuspendLayout();

            Dock = DockStyle.Fill;
            BackColor = UiTheme.Bg;

           
            var lbl = new Label
            {
                Text = "Search in contents",
                Font = UiTheme.H1,
                ForeColor = UiTheme.Text,
                Location = new Point(30, 20),
                AutoSize = true
            };

           
            txtQuery = new TextBox();
            txtQuery.Location = new Point(30, 80);
            txtQuery.Width = 360;
            txtQuery.Font = UiTheme.Body;

            
            btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Location = new Point(410, 78);
            btnSearch.BackColor = UiTheme.Primary;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;

          
            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new Point(30, 120);
            btnBack.FlatStyle = FlatStyle.Flat;

           
            grid = new DataGridView();
            grid.Location = new Point(30, 170);
            grid.Size = new Size(820, 380);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = UiTheme.Card;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = UiTheme.Border;
            grid.AutoGenerateColumns = false;

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Title",
                DataPropertyName = nameof(BookViewModel.Title),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 40
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Author",
                DataPropertyName = nameof(BookViewModel.Author),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Year",
                DataPropertyName = nameof(BookViewModel.PublishYear),
                Width = 80
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ISBN",
                DataPropertyName = nameof(BookViewModel.ISBN),
                Width = 170
            });
            grid.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colOpen",
                HeaderText = "Actions",
                Text = "Open",
                UseColumnTextForButtonValue = true,
                Width = 120
            });

            btnSearch.Click += btnSearch_Click;
            btnBack.Click += btnBack_Click;
            grid.CellClick += grid_CellClick;

            Controls.Add(lbl);
            Controls.Add(txtQuery);
            Controls.Add(btnSearch);
            Controls.Add(btnBack);
            Controls.Add(grid);

            ResumeLayout(false);
        }
    }
}
