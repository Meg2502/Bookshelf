
using BookshelfDAL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Interfaces
{
    public interface ISearchRepo
    {
        (List<BookDTO>, List<AuthorDTO>) GetSearchResults(string searchstring); 
        List<BookDTO> GetBookSearchResults(string searchstring);
    }
}