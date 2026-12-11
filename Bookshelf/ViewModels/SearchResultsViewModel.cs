using BookshelfBL.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Bookshelf.ViewModels
{
    public class SearchResultsViewModel
    {
        public string SearchString { get; set; } = string.Empty;
        public List<BookModel> Books { get; set; } = new List<BookModel>();
        public List<AuthorModel> Authors { get; set; } = new List<AuthorModel>();

        public bool HasResults => Books.Count > 0 || Authors.Count > 0;
    }

    public class BookSearchViewModel
    {
        public int Id { get;  set; }
        public string Title { get; set; }

        public string AuthorName { get; set; }
        public AuthorModel Author { get; set; }
        
        public List<BookshelfBL.Genre>? Genres { get; set; } = new();

        public string? Description { get; set; }

        public DateOnly? ReleaseDate { get; set; }
        public string? Publisher { get; set; }

    }

    public class AuthorSearchViewModel
    {
        public int Id { get;  set; }
        public string Name { get;  set; }
        public DateOnly Birthdate { get;  set; }

    }


    public class LogBookResultsViewModel
    {
        public string SearchString { get; set; } = string.Empty;
        public List<BookModel> Books { get; set; } = new List<BookModel>();
        public bool HasResults => Books.Count > 0;
    }
}