using BookshelfDAL.Author;
using BookshelfDAL.Book;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Interfaces
{
    public interface ISearchRepo
    {
        public List<BookDTO> GetBookSearchResults(string searchstring);
        public List<AuthorDTO> GetAuthorSearchResults(string searchstring);
    }
}
