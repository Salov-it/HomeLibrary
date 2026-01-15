using HomeLibrary.Web.WebForms.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    partial class EditView
    {
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private NumericUpDown numYear;
        private TextBox txtIsbn;
        private TextBox txtContents;
        private Button btnSave;
        private Button btnBack;

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.Bg;

            int y = 20;

            Controls.Add(MakeLabel("Title", y));
            y += 28;
            txtTitle = MakeInput(y);

            y += 46;
            Controls.Add(MakeLabel("Author", y));
            y += 28;
            txtAuthor = MakeInput(y);

            y += 46;
            Controls.Add(MakeLabel("Year", y));
            y += 28;
            numYear = new NumericUpDown();
            numYear.Location = new Point(30, y);
            numYear.Width = 200;
            numYear.Maximum = 2100;
            numYear.Minimum = 0;
            numYear.Font = UiTheme.Body;

            y += 46;
            Controls.Add(MakeLabel("ISBN", y));
            y += 28;
            txtIsbn = MakeInput(y);

            y += 46;
            Controls.Add(MakeLabel("Contents (one chapter per line)", y));
            y += 28;

            txtContents = new TextBox();
            txtContents.Location = new Point(30, y);
            txtContents.Size = new Size(500, 220);
            txtContents.BorderStyle = BorderStyle.FixedSingle;

            
            txtContents.Multiline = true;
            txtContents.AcceptsReturn = true;
            txtContents.AcceptsTab = false;
            txtContents.ScrollBars = ScrollBars.Vertical;
            txtContents.WordWrap = false;

            txtContents.Font = UiTheme.Body;

            y += 240;

            btnSave = new Button();
            btnSave.Text = "Update";
            btnSave.Location = new Point(30, y);
            btnSave.BackColor = UiTheme.Primary;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;

            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new Point(140, y);
            btnBack.FlatStyle = FlatStyle.Flat;

            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;

            Controls.Add(txtTitle);
            Controls.Add(txtAuthor);
            Controls.Add(numYear);
            Controls.Add(txtIsbn);
            Controls.Add(txtContents);
            Controls.Add(btnSave);
            Controls.Add(btnBack);

            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
            Padding = new Padding(40, 30, 40, 30);
            AutoScroll = true;

        }

        private Label MakeLabel(string text, int y)
        {
            var lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(30, y);
            lbl.AutoSize = true;
            lbl.Font = UiTheme.Body;
            lbl.ForeColor = UiTheme.Text;
            return lbl;
        }

        private TextBox MakeInput(int y)
        {
            var tb = new TextBox();
            tb.Location = new Point(30, y);
            tb.Width = 360;
            tb.Font = UiTheme.Body;
            return tb;
        }
    }
}
