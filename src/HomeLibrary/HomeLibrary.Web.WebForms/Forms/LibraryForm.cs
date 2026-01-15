using HomeLibrary.Web.WebForms.Controllers;
using HomeLibrary.Web.WebForms.ViewModels;
using HomeLibrary.Web.WebForms.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Web.WebForms.Forms
{
    public sealed partial class LibraryForm : Form
    {
        private readonly BooksWinFormsController _controller;

        private readonly IndexView _index;
        private readonly DetailsView _details;
        private readonly EditView _edit;
        private readonly SearchView _search;
        private readonly CreateView _create;

        public LibraryForm(BooksWinFormsController controller)
        {
            InitializeComponent();

            _controller = controller;

            _index = new IndexView { Dock = DockStyle.Fill };
            _details = new DetailsView { Dock = DockStyle.Fill };
            _edit = new EditView { Dock = DockStyle.Fill };
            _search = new SearchView { Dock = DockStyle.Fill };
            _create = new CreateView { Dock = DockStyle.Fill };

           
            _index.OpenRequested += id => _ = ShowDetails(id);

           
            _details.Back += () => _ = ShowIndex();
            _details.Edit += id => _ = ShowEdit(id);

            
            _edit.Back += () => _ = ShowDetails(((BookViewModel)_edit.Tag!).Id);
            _edit.Save += async vm =>
            {
                await _controller.Edit(vm);
                await ShowDetails(vm.Id);
            };

           
            _search.Back += () => _ = ShowIndex();
            _search.Search += async q =>
            {
                var result = await _controller.SearchByChapter(q);
                _search.BindResults(result);
            };
            _search.Open += id => _ = ShowDetails(id);

            
            _create.Back += () => _ = ShowIndex();
            _create.Save += async vm =>
            {
                await _controller.Create(vm);
                await ShowIndex();
            };

            _index.DeleteRequested += async id =>
            {
                await _controller.Delete(id);
                await ShowIndex();
            };


           
            btnAdd.Click += (_, __) => ShowCreate();
            btnSearch.Click += (_, __) => ShowSearch();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await ShowIndex();
        }

        

        private async Task ShowIndex()
        {
            var list = await _controller.Index();
            _index.Bind(list);
            Show(_index);
        }

        private async Task ShowDetails(int id)
        {
            var vm = await _controller.Details(id);
            _details.Bind(vm);
            Show(_details);
        }

        private async Task ShowEdit(int id)
        {
            var vm = await _controller.Edit(id);
            if (vm == null) return;

            _edit.Bind(vm);
            Show(_edit);
        }

        private void ShowSearch()
        {
            _search.BindEmpty();
            Show(_search);
        }

        private void ShowCreate()
        {
            _create.BindEmpty();
            Show(_create);
        }

        private void Show(Control view)
        {
            viewHost.Controls.Clear();
            viewHost.Controls.Add(view);
        }
    }
}