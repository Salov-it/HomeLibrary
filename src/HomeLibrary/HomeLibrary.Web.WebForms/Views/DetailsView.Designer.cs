using HomeLibrary.Web.WebForms.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Views
{
    partial class DetailsView
    {
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblYear;
        private Label lblIsbn;
        private ListBox chaptersList;
        private Button btnBack;
        private Button btnEdit;


        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblAuthor = new Label();
            lblYear = new Label();
            lblIsbn = new Label();
            chaptersList = new ListBox();
            btnBack = new Button();
            btnEdit = new Button();
            SuspendLayout();
          

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(60, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(0, 50);
            lblTitle.TabIndex = 0;
            

            lblAuthor.AutoSize = true;
            lblAuthor.ForeColor = Color.FromArgb(100, 116, 139);
            lblAuthor.Location = new Point(60, 100);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(0, 20);
            lblAuthor.TabIndex = 1;
           

            lblYear.AutoSize = true;
            lblYear.ForeColor = Color.FromArgb(100, 116, 139);
            lblYear.Location = new Point(60, 125);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(0, 20);
            lblYear.TabIndex = 2;
           

            lblIsbn.AutoSize = true;
            lblIsbn.ForeColor = Color.FromArgb(100, 116, 139);
            lblIsbn.Location = new Point(60, 150);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(0, 20);
            lblIsbn.TabIndex = 3;
            

            chaptersList.BorderStyle = BorderStyle.None;
            chaptersList.Font = new Font("Segoe UI", 10F);
            chaptersList.ItemHeight = 23;
            chaptersList.Location = new Point(20, 170);
            chaptersList.Name = "chaptersList";
            chaptersList.Size = new Size(400, 184);
            chaptersList.TabIndex = 4;
            

            btnBack.BackColor = Color.FromArgb(79, 70, 229);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(20, 400);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
           

            btnEdit.BackColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.FromArgb(79, 70, 229);
            btnEdit.Location = new Point(140, 400);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            
            
            AutoScroll = true;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(lblTitle);
            Controls.Add(lblAuthor);
            Controls.Add(lblYear);
            Controls.Add(lblIsbn);
            Controls.Add(chaptersList);
            Controls.Add(btnBack);
            Controls.Add(btnEdit);
            Margin = new Padding(0);
            Name = "DetailsView";
            Padding = new Padding(40, 30, 40, 30);
            Size = new Size(1396, 483);
            ResumeLayout(false);
            PerformLayout();


        }
    }
}
