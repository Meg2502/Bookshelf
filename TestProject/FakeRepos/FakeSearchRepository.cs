using BookshelfDAL.Author;
using BookshelfDAL.Book;
using BookshelfDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TestProject.FakeRepos
{
    internal class FakeSearchRepository : ISearchRepo
    {
        public List<BookDTO> Books { get; } = new();
        public List<AuthorDTO> Authors { get; } = new();

        public List<BookDTO> GetBookSearchResults(string searchstring)
        {
            return Books
                .Where(book => book.Title.Contains(
                    searchstring,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<AuthorDTO> GetAuthorSearchResults(string searchstring)
        {
            return Authors
                .Where(author => author.Name.Contains(
                    searchstring,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}