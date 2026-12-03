using System.Collections.Generic;
using BookshelfBL.Models;

namespace Bookshelf.ViewModels
{
    public class SearchResultsViewModel
    {
        public string SearchString { get; set; } = string.Empty;
        public List<BookSearchModel> Books { get; set; } = new List<BookSearchModel>();
        public List<AuthorSearchModel> Authors { get; set; } = new List<AuthorSearchModel>();

        public bool HasResults => Books.Count > 0 || Authors.Count > 0;
    }

    public class LogBookResultsViewModel
    {
        public string SearchString { get; set; } = string.Empty;
        public List<BookSearchModel> Books { get; set; } = new List<BookSearchModel>();
        public bool HasResults => Books.Count > 0;
    }
}