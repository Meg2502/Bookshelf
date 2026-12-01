using BookshelfDAL.Book;
using BookshelfDAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace TestProject.FakeRepos
{
    public class FakeBookRepository : IBookRepo
    {
        public List<BookDTO> Books { get; } = new List<BookDTO>();

        public bool AddWasCalled { get; private set; }

        public void Add(BookDTO dto)
        {
            AddWasCalled = true;
            Books.Add(dto);
        }

        public bool BookExists(string title, int authorId)
        {
            return Books.Any(book =>
                book.Title == title &&
                book.AuthorId == authorId);
        }

    }
}

