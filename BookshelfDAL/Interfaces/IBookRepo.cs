using BookshelfDAL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Interfaces
{
    public interface IBookRepo
    {
        int Add(BookDTO dto);
        bool BookExists(string title, int AuthorId);
        //List<BookDTO> GetBooksForList();
        BookDTO GetOneBook(int id);
    }
}
