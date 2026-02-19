using BookShop2.Classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BookShop2;

namespace BookShop2
{
    public partial class BookEditForm : Form
    {
        public Book BookData { get; private set; }

        List<Author> auths;
        List<Genre> gens;

        public BookEditForm(List<Author> authors, List<Genre> genres, Book oldbook = null)
        {
            InitializeComponent();

            auths = authors;
            gens = genres;

            // заполняем списки
            comboAuthor.DataSource = null;
            comboAuthor.DataSource = authors;
            comboAuthor.DisplayMember = "Name";
            comboAuthor.ValueMember = "Id";

            comboGenre.DataSource = null;
            comboGenre.DataSource = genres;
            comboGenre.DisplayMember = "Name";
            comboGenre.ValueMember = "Id";

            if (oldbook != null)
            {
                this.Text = "Изменить книгу";

                txtTitle.Text = oldbook.Name;

                // автор
                for (int i = 0; i < authors.Count; i++)
                {
                    if (authors[i].Name == oldbook.Author)
                    {
                        comboAuthor.SelectedValue = authors[i].Id;
                        break;
                    }
                }

                // жанр
                for (int i = 0; i < genres.Count; i++)
                {
                    if (genres[i].Name == oldbook.Genre)
                    {
                        comboGenre.SelectedValue = genres[i].Id;
                        break;
                    }
                }

                rbYes.Checked = oldbook.Discount;
                rbNo.Checked = !oldbook.Discount;
            }
            else
            {
                this.Text = "Добавление книги";

                if (comboAuthor.Items.Count > 0)
                    comboAuthor.SelectedIndex = 0;

                if (comboGenre.Items.Count > 0)
                    comboGenre.SelectedIndex = 0;

                rbNo.Checked = true;
            }

            btnOK.Click += btnOK_Click;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Введите название книги.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboAuthor.SelectedValue == null)
            {
                MessageBox.Show("Выберите автора.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboGenre.SelectedValue == null)
            {
                MessageBox.Show("Выберите жанр.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string aname = "";
            for (int i = 0; i < auths.Count; i++)
            {
                if (auths[i].Id == (int)comboAuthor.SelectedValue)
                {
                    aname = auths[i].Name;
                    break;
                }
            }

            string gname = "";
            for (int i = 0; i < gens.Count; i++)
            {
                if (gens[i].Id == (int)comboGenre.SelectedValue)
                {
                    gname = gens[i].Name;
                    break;
                }
            }

            BookData = new Book();
            BookData.Name = txtTitle.Text.Trim();
            BookData.Author = aname;
            BookData.Genre = gname;
            BookData.Discount = rbYes.Checked;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Добавьте этот метод, если хотите оставить подписку в дизайнере
        // private void BookEditForm_Load(object sender, EventArgs e)
        // {
        //     // Можно оставить пустым
        // }
    }
}
