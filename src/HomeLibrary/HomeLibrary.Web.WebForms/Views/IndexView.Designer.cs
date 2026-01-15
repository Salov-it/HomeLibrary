using HomeLibrary.Web.WebForms.UI;
using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    partial class IndexView
    {
        private DataGridView gridBooks;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            gridBooks = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridBooks).BeginInit();
            SuspendLayout();
          
            gridBooks.AllowUserToAddRows = false;
            gridBooks.AllowUserToDeleteRows = false;
            gridBooks.AllowUserToResizeRows = false;
            gridBooks.BackgroundColor = Color.White;
            gridBooks.BorderStyle = BorderStyle.None;
            gridBooks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle1.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            gridBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridBooks.ColumnHeadersHeight = 42;
            gridBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridBooks.DefaultCellStyle = dataGridViewCellStyle2;
            gridBooks.Dock = DockStyle.Fill;
            gridBooks.EnableHeadersVisualStyles = false;
            gridBooks.GridColor = Color.FromArgb(226, 232, 240);
            gridBooks.Location = new Point(0, 0);
            gridBooks.MultiSelect = false;
            gridBooks.Name = "gridBooks";
            gridBooks.ReadOnly = true;
            gridBooks.RowHeadersVisible = false;
            gridBooks.RowHeadersWidth = 51;
            gridBooks.RowTemplate.Height = 52;
            gridBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridBooks.Size = new Size(1396, 799);
            gridBooks.TabIndex = 0;
          
            Controls.Add(gridBooks);
            Name = "IndexView";
            Size = new Size(1396, 799);
            ((System.ComponentModel.ISupportInitialize)gridBooks).EndInit();
            ResumeLayout(false);
        }
    }
}
