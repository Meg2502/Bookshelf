using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Models
{
    public class SearchResult
    {
        public List<BookSearchModel> Books { get; set; } = new List<BookSearchModel>();
        public List<AuthorSearchModel> Authors { get; set; } = new List<AuthorSearchModel>();
    }

    public class BookSearchModel 
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string AuthorName { get; private set; }

        public BookSearchModel (int id, string title, string authorname)
        {
            Id = id;
            Title = title;
            AuthorName = authorname;
        }
    }

    public class AuthorSearchModel
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public DateOnly Birthdate { get; private set; }

        public AuthorSearchModel(int id, string name, DateOnly birthdate)
        {
            Id = id;
            Name = name;
            Birthdate = birthdate;
        }
    }
}
