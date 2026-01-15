using HomeLibrary.Web.WebForms.UI;
using HomeLibrary.Web.WebForms.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace HomeLibrary.Web.WebForms.Forms
{
    partial class LibraryForm
    {
        private Panel root;
        private Panel topBar;
        private Label lblTitle;
        private FlowLayoutPanel actionBar;
        private Button btnAdd;
        private Button btnSearch;

        private Panel content;
        private Panel card;
        private Panel viewHost;

        private void InitializeComponent()
        {
            SuspendLayout();

            root = new Panel();
            root.Dock = DockStyle.Fill;
            root.BackColor = UiTheme.Bg;

            
            topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 90;
            topBar.BackColor = Color.White;

            lblTitle = new Label();
            lblTitle.Text = "Home Library";
            lblTitle.Font = UiTheme.H1;
            lblTitle.ForeColor = UiTheme.Text;
            lblTitle.Location = new Point(30, 22);
            lblTitle.AutoSize = true;

            topBar.Controls.Add(lblTitle);

            
            actionBar = new FlowLayoutPanel();
            actionBar.Dock = DockStyle.Top;
            actionBar.Height = 60;
            actionBar.Padding = new Padding(30, 10, 0, 0);
            actionBar.WrapContents = false;
            actionBar.BackColor = Color.White;

            btnAdd = new Button();
            btnAdd.Text = "Add book";
            btnAdd.Width = 120;
            btnAdd.Height = 36;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.BackColor = UiTheme.Primary;
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatAppearance.BorderSize = 0;

            btnSearch = new Button();
            btnSearch.Text = "Search in contents";
            btnSearch.Width = 170;
            btnSearch.Height = 36;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.BackColor = Color.FromArgb(224, 231, 255);
            btnSearch.ForeColor = UiTheme.Primary;
            btnSearch.FlatAppearance.BorderSize = 0;

            actionBar.Controls.Add(btnAdd);
            actionBar.Controls.Add(btnSearch);

            
            content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(30, 0, 30, 30);
            content.BackColor = UiTheme.Bg;

           
            card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = UiTheme.Card;
            card.Padding = new Padding(16);
            card.BorderStyle = BorderStyle.FixedSingle;

          
            viewHost = new Panel();
            viewHost.Dock = DockStyle.Fill;
            viewHost.BackColor = UiTheme.Card;

            card.Controls.Add(viewHost);
            content.Controls.Add(card);

            root.Controls.Add(content);
            root.Controls.Add(actionBar);
            root.Controls.Add(topBar);

            Controls.Add(root);

            Text = "Home Library";
            ClientSize = new Size(980, 640);

            ResumeLayout(false);
        }

    }
}
