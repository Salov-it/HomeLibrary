using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Forms
{
    partial class BookDetailsForm
    {
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblYear;
        private Label lblIsbn;
        private ListBox listChapters;
        private Button btnBack;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblAuthor = new Label();
            lblYear = new Label();
            lblIsbn = new Label();
            listChapters = new ListBox();
            btnBack = new Button();

            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;

            lblAuthor.Location = new Point(20, 70);
            lblYear.Location = new Point(20, 95);
            lblIsbn.Location = new Point(20, 120);

            listChapters.Location = new Point(20, 170);
            listChapters.Size = new Size(400, 180);

            btnBack.Text = "Back";
            btnBack.Location = new Point(20, 370);
            btnBack.Click += (s, e) => Close();

            Controls.Add(lblTitle);
            Controls.Add(lblAuthor);
            Controls.Add(lblYear);
            Controls.Add(lblIsbn);
            Controls.Add(listChapters);
            Controls.Add(btnBack);

            Text = "Book details";
            ClientSize = new Size(460, 430);
        }
    }
}