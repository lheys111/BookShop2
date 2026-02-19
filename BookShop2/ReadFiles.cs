using BookShop2;
using System;
using System.Collections.Generic;
using System.IO;

namespace BookShop2.Classes
{
    public class ReadFile
    {
        public static List<Author> ReadAuthors(string file)
        {
            List<Author> authors = new List<Author>();

            string[] lines = File.ReadAllLines(file);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                string[] author = line.Split(new string[] { ". " }, StringSplitOptions.None);

                Author a = new Author();
                a.Id = int.Parse(author[0]);
                a.Name = author[1];

                authors.Add(a);
            }

            return authors;
        }

        public static List<Genre> ReadGenres(string file)
        {
            List<Genre> genres = new List<Genre>();

            string[] lines = File.ReadAllLines(file);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                string[] genre = line.Split(new string[] { ". " }, StringSplitOptions.None);

                Genre g = new Genre();
                g.Id = int.Parse(genre[0]);
                g.Name = genre[1];

                genres.Add(g);
            }

            return genres;
        }

        public static List<Book> ReadBooks(string file, List<Author> authors, List<Genre> genres)
        {
            List<Book> books = new List<Book>();

            string[] lines = File.ReadAllLines(file);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];


                string[] idBook = line.Split(new string[] { ". " }, StringSplitOptions.None);
                string[] dataBook = idBook[1].Split(new string[] { ", " }, StringSplitOptions.None);

                int authorId = int.Parse(dataBook[1]);
                int genreId = int.Parse(dataBook[2]);

                string authorName = "";
                for (int j = 0; j < authors.Count; j++)
                {
                    if (authors[j].Id == authorId)
                    {
                        authorName = authors[j].Name;
                        break;
                    }
                }

                string genreName = "";
                for (int j = 0; j < genres.Count; j++)
                {
                    if (genres[j].Id == genreId)
                    {
                        genreName = genres[j].Name;
                        break;
                    }
                }

                Book b = new Book();
                b.Id = int.Parse(idBook[0]);
                b.Name = dataBook[0];
                b.Author = authorName;
                b.Genre = genreName;
                b.Discount = bool.Parse(dataBook[3]);

                books.Add(b);
            }

            return books;
        }
    }
}
