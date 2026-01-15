using HomeLibrary.Web.WebForms.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    partial class CreateView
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

            int y = 24;

            Controls.Add(MakeLabel("Title", y));
            txtTitle = MakeInput(y += 26);

            Controls.Add(MakeHint("Up to 200 characters", y += 28));

            Controls.Add(MakeLabel("Author", y += 36));
            txtAuthor = MakeInput(y += 26);
            Controls.Add(MakeHint("Up to 200 characters", y += 28));

            Controls.Add(MakeLabel("Year", y += 36));
            numYear = new NumericUpDown
            {
                Location = new Point(30, y += 26),
                Width = 160,
                Minimum = 1500,
                Maximum = DateTime.Now.Year,
                Value = DateTime.Now.Year
            };

            Controls.Add(MakeLabel("ISBN", y += 40));
            txtIsbn = MakeInput(y += 26);

            Controls.Add(MakeLabel("Contents", y += 40));
            txtContents = new TextBox
            {
                Location = new Point(30, y += 26),
                Size = new Size(520, 200),
                Multiline = true,
                AcceptsReturn = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(30, y += 220),
                BackColor = UiTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;

            btnBack = new Button
            {
                Text = "Back",
                Location = new Point(140, y),
                FlatStyle = FlatStyle.Flat
            };

            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;

            Controls.AddRange(new Control[] { txtTitle, txtAuthor, numYear, txtIsbn, txtContents, btnSave, btnBack });
        }

        private Label MakeLabel(string text, int y)
            => new() { Text = text, Location = new Point(30, y), AutoSize = true };

        private Label MakeHint(string text, int y)
            => new() { Text = text, ForeColor = UiTheme.Muted, Location = new Point(30, y), AutoSize = true };

        private TextBox MakeInput(int y)
            => new() { Location = new Point(30, y), Width = 360 };
    }
}
