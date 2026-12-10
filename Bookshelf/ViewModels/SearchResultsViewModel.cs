using System.Collections.Generic;
using BookshelfBL.Models;

namespace Bookshelf.ViewModels
{
    public class SearchResultsViewModel
    {
        public string SearchString { get; set; } = string.Empty;
        public List<BookModel> Books { get; set; } = new List<BookModel>();
        public List<AuthorModel> Authors { get; set; } = new List<AuthorModel>();

        public bool HasResults => Books.Count > 0 || Authors.Count > 0;
    }

    public class LogBookResultsViewModel
    {
        public string SearchString { get; set; } = string.Empty;
        public List<BookModel> Books { get; set; } = new List<BookModel>();
        public bool HasResults => Books.Count > 0;
    }
}