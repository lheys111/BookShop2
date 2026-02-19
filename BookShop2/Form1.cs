using BookShop2.Classes;
using BookShop2;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BookShop2
{
    public partial class Form1 : Form
    {
        private static List<Author> authors = ReadFile.ReadAuthors("Files/Authors.txt");
        private static List<Genre> genres = ReadFile.ReadGenres("Files/Genres.txt");
        private List<Book> books = ReadFile.ReadBooks("Files/Books.txt", authors, genres);

        private BindingSource _booksBindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();

      
            List<Author> allAuthors = new List<Author>();
            Author all = new Author();
            all.Id = -1;
            all.Name = "Все авторы";
            allAuthors.Add(all);

            for (int i = 0; i < authors.Count; i++)
            {
                allAuthors.Add(authors[i]);
            }

            FilterAuthor.DataSource = allAuthors;
            FilterAuthor.DisplayMember = "Name";
            FilterAuthor.ValueMember = "Id";
            FilterAuthor.SelectedValue = -1;

            List<Genre> allGenres = new List<Genre>();
            Genre allG = new Genre();
            allG.Id = -1;
            allG.Name = "Все жанры";
            allGenres.Add(allG);

            for (int i = 0; i < genres.Count; i++)
            {
                allGenres.Add(genres[i]);
            }

            FilterGenre.DataSource = allGenres;
            FilterGenre.DisplayMember = "Name";
            FilterGenre.ValueMember = "Id";
            FilterGenre.SelectedValue = -1;

            // таюлица настройка
            BookList.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "Id";
            colId.HeaderText = "ID";
            BookList.Columns.Add(colId);

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Название";
            BookList.Columns.Add(colName);

            DataGridViewTextBoxColumn colAuthor = new DataGridViewTextBoxColumn();
            colAuthor.DataPropertyName = "Author";
            colAuthor.HeaderText = "Автор";
            BookList.Columns.Add(colAuthor);

            DataGridViewTextBoxColumn colGenre = new DataGridViewTextBoxColumn();
            colGenre.DataPropertyName = "Genre";
            colGenre.HeaderText = "Жанр";
            BookList.Columns.Add(colGenre);

            _booksBindingSource.DataSource = books;
            BookList.DataSource = _booksBindingSource;
        }

        private void FilterAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void FilterGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (FilterAuthor.SelectedValue == null) return;
            if (FilterGenre.SelectedValue == null) return;

            int AuthorId = (int)FilterAuthor.SelectedValue;
            int GenreId = (int)FilterGenre.SelectedValue;

            List<Book> result = new List<Book>();

            for (int i = 0; i < books.Count; i++)
            {
                Book oneBook = books[i];

                bool authorOk = false;
                bool genreOk = false;

                // Проверка
                if (AuthorId == -1)
                {
                    authorOk = true;
                }
                else
                {
                    string wantedAuthor = "";
                    for (int j = 0; j < authors.Count; j++)
                    {
                        if (authors[j].Id == AuthorId)
                        {
                            wantedAuthor = authors[j].Name;
                            break;
                        }
                    }
                    if (oneBook.Author == wantedAuthor)
                    {
                        authorOk = true;
                    }
                }

                if (GenreId == -1)
                {
                    genreOk = true;
                }
                else
                {
                    string wantedGenre = "";
                    for (int j = 0; j < genres.Count; j++)
                    {
                        if (genres[j].Id == GenreId)
                        {
                            wantedGenre = genres[j].Name;
                            break;
                        }
                    }
                    if (oneBook.Genre == wantedGenre)
                    {
                        genreOk = true;
                    }
                }

                if (authorOk && genreOk)
                {
                    result.Add(oneBook);
                }
            }

            _booksBindingSource.DataSource = result;
            _booksBindingSource.ResetBindings(false);
        }

        private void BookList_SelectionChanged(object sender, EventArgs e)
        {
            if (BookList.SelectedRows.Count > 0)
            {
                Book selectedBook = (Book)BookList.SelectedRows[0].DataBoundItem;

                txtName.Text = selectedBook.Name;
                txtAuthor.Text = selectedBook.Author;

                if (selectedBook.Discount == true)
                {
                    rbYes.Checked = true;
                    rbNo.Checked = false;
                }
                else
                {
                    rbYes.Checked = false;
                    rbNo.Checked = true;
                }
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            BookEditForm editForm = new BookEditForm(authors, genres);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                int newId = 1;
                if (books.Count > 0)
                {
                    int max = 0;
                    for (int i = 0; i < books.Count; i++)
                    {
                        if (books[i].Id > max)
                        {
                            max = books[i].Id;
                        }
                    }
                    newId = max + 1;
                }

                Book newBook = editForm.BookData;
                newBook.Id = newId;
                books.Add(newBook);
                ApplyFilters();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (BookList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для удаления.");
                return;
            }

            Book selectedBook = (Book)BookList.SelectedRows[0].DataBoundItem;

            DialogResult result = MessageBox.Show("Удалить книгу \"" + selectedBook.Name + "\"?",
                "Подтверждение", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                books.Remove(selectedBook);
                ApplyFilters();

                txtName.Text = "";
                txtAuthor.Text = "";
                rbNo.Checked = true;
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (BookList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для редактирования!");
                return;
            }

            Book selectedBook = (Book)BookList.SelectedRows[0].DataBoundItem;

            BookEditForm editForm = new BookEditForm(authors, genres, selectedBook);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                Book updatedBook = editForm.BookData;

                selectedBook.Name = updatedBook.Name;
                selectedBook.Author = updatedBook.Author;
                selectedBook.Genre = updatedBook.Genre;
                selectedBook.Discount = updatedBook.Discount;

                _booksBindingSource.ResetBindings(false);
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}